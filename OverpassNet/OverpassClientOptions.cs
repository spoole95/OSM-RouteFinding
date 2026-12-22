namespace OverpassNet;

public class OverpassClientOptions
{
    /// <summary>
    /// The main public server
    /// </summary>
    public static readonly Uri PublicServer = new("https://www.overpass-api.de/api/interpreter");

    /// <summary>
    /// Interpreter addresses of the servers to use, in order of preference.
    /// When one is busy or unreachable the next is tried straight away, so they should all hold the data you need.
    /// </summary>
    public IReadOnlyList<Uri> Endpoints { get; set; } = [PublicServer];

    /// <summary>
    /// Identifies your application to the Overpass server, public servers reject requests without one.
    /// Ignored when the HttpClient already has a default User-Agent.
    /// </summary>
    public string UserAgent { get; set; } = "OverpassNet";

    /// <summary>
    /// How many more times to go through the servers, after all of them have been busy or unreachable
    /// </summary>
    public int MaxRetries { get; set; } = 5;

    /// <summary>
    /// Approximate delay before the first retry, doubled for each one after.
    /// A longer Retry-After from the server takes priority.
    /// </summary>
    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(2);
}
