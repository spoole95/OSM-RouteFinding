using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OverpassNet.Entities;
using OverpassNet.Query;
using System.Net;
using System.Text.RegularExpressions;

namespace OverpassNet;

//Similar examples https://github.com/OsmSharp/io-api (OSM read/write api, not overpass specific read only)
public class OverpassClient
{
    private readonly HttpClient _client;
    private readonly OverpassClientOptions _options;
    private readonly ILogger<OverpassClient> _logger;

    /// <param name="client">Used for all requests, so its timeout, proxy and handlers apply</param>
    /// <param name="options">Servers and retries, or null to use the main public server</param>
    /// <param name="logger">Receives a warning each time a request is retried, or null for no logging</param>
    public OverpassClient(HttpClient client, OverpassClientOptions? options = null, ILogger<OverpassClient>? logger = null)
    {
        _client = client;
        _options = options ?? new OverpassClientOptions();
        _logger = logger ?? NullLogger<OverpassClient>.Instance;

        if (_options.Endpoints.Count == 0)
        {
            throw new ArgumentException("At least one endpoint is needed", nameof(options));
        }
    }

    /// <summary>
    /// Run a query
    /// </summary>
    /// <exception cref="InvalidOperationException">The query has no output, or would search the whole planet</exception>
    /// <exception cref="OverpassException">The server rejected the query, or could not complete it</exception>
    public Task<ElementCollection> GetAsync(OverpassQueryBuilder query, CancellationToken cancellationToken = default) =>
        GetAsync(query.Build(), cancellationToken);

    /// <summary>
    /// Run a query written in Overpass QL.
    /// <b>Never include text from users, even with $"...".</b> It is sent as it is, so they could change the query.
    /// Prefer <see cref="GetAsync(OverpassQueryBuilder, CancellationToken)"/>, which is safe
    /// </summary>
    /// <param name="query">The query. [out:json] is added when missing, and replaces any other output format</param>
    /// <param name="cancellationToken"></param>
    /// <exception cref="OverpassException">The server rejected the query, or could not complete it</exception>
    public async Task<ElementCollection> GetAsync(string query, CancellationToken cancellationToken = default)
    {
        query = QueryText.WithJsonOutput(query);
        var retryDelay = _options.RetryDelay;

        for (var attempt = 0; ; attempt++)
        {
            //The shortest time any of the servers asked us to wait
            var serverDelay = TimeSpan.MaxValue;

            for (var i = 0; i < _options.Endpoints.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var endpoint = _options.Endpoints[i];
                var isLastServer = i == _options.Endpoints.Count - 1;
                TimeSpan? retryAfter = null;
                try
                {
                    using var response = await Send(endpoint, query, cancellationToken).ConfigureAwait(false);
                    retryAfter = GetRetryAfter(response);
                    return ReadElements(await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false), response.StatusCode);
                }
                catch (Exception e) when (IsTransient(e) && !(isLastServer && attempt >= _options.MaxRetries))
                {
                    _logger.LogWarning(e, "Error fetching osm data from {Endpoint}, attempt {Attempt}", endpoint, attempt + 1);
                }
                catch (TaskCanceledException e) when (e.InnerException is TimeoutException && !isLastServer)
                {
                    //Another server may be quicker, but don't make a server repeat a query that is too slow for it
                    _logger.LogWarning(e, "Timed out fetching osm data from {Endpoint}", endpoint);
                }

                var delay = retryAfter ?? TimeSpan.Zero;
                serverDelay = delay < serverDelay ? delay : serverDelay;
            }

            //Vary the delay so that clients which failed together don't all retry together
            var backoff = retryDelay * (0.75 + Random.Shared.NextDouble() / 2);
            await Task.Delay(serverDelay > backoff ? serverDelay : backoff, cancellationToken).ConfigureAwait(false);
            retryDelay *= 2;
        }
    }

    private async Task<HttpResponseMessage> Send(Uri endpoint, string query, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, endpoint) { Content = new StringContent(query) };
        if (_client.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            request.Headers.UserAgent.ParseAdd(_options.UserAgent);
        }

        return await _client.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }

    private static ElementCollection ReadElements(string body, HttpStatusCode statusCode)
    {
        if (statusCode != HttpStatusCode.OK)
        {
            var isBusy = statusCode is HttpStatusCode.TooManyRequests
                or HttpStatusCode.BadGateway
                or HttpStatusCode.ServiceUnavailable
                or HttpStatusCode.GatewayTimeout;
            throw new OverpassException($"Error {statusCode}: {GetErrorText(body)}", statusCode, isBusy);
        }

        if (!body.AsSpan().TrimStart().StartsWith("{"))
        {
            //If the database is unavailable, Overpass responds with an OK status and an html error page.
            //Anything else is most likely the result in another format, which retrying won't change
            var isErrorPage = body.Contains("<html", StringComparison.OrdinalIgnoreCase);
            throw new OverpassException(isErrorPage
                ? $"The server returned an error page: {GetErrorText(body)}"
                : $"The server did not return json: {GetErrorText(body)}", statusCode, isErrorPage);
        }

        var elements = OsmSerializer.Deserialize(body) ?? new ElementCollection();

        //Overpass sends the status before the query finishes, so timeouts and memory limits are only reported in the
        //body, along with whatever partial data had been found
        if (elements.Remark?.Contains("runtime error", StringComparison.OrdinalIgnoreCase) ?? false)
        {
            throw new OverpassException(elements.Remark, statusCode);
        }

        //Overpass only describes the licence in a sentence, so fill in the same fields as the OpenStreetMap API.
        //That keeps the licence with the data when it is saved or passed on
        elements.Copyright ??= OsmLicense.Copyright;
        elements.Attribution ??= OsmLicense.AttributionUrl;
        elements.License ??= OsmLicense.LicenseUrl;

        return elements;
    }

    /// <summary>
    /// Get the error messages from an Overpass html error page, or the start of the body when there are none
    /// </summary>
    private static string GetErrorText(string body)
    {
        var errors = Regex.Matches(body, "<strong[^>]*>Error</strong>:(.*?)</p>", RegexOptions.Singleline)
            .Select(x => WebUtility.HtmlDecode(x.Groups[1].Value).Trim())
            .ToList();

        const int maxLength = 500;
        return errors.Count > 0 ? string.Join(' ', errors)
            : body.Length > maxLength ? body[..maxLength] + "..."
            : body;
    }

    private static bool IsTransient(Exception exception) =>
        exception is HttpRequestException or OverpassException { IsTransient: true };

    private static TimeSpan? GetRetryAfter(HttpResponseMessage response)
    {
        var header = response.Headers.RetryAfter;
        return header?.Delta ?? header?.Date - DateTimeOffset.UtcNow;
    }
}
