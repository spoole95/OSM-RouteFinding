using System.Net;

namespace OverpassNet;

/// <summary>
/// The Overpass server rejected a query, or could not complete it
/// </summary>
public class OverpassException(string message, HttpStatusCode statusCode, bool isTransient = false) : IOException(message)
{
    /// <summary>
    /// Status of the response. This can be OK, as Overpass may start responding before a query fails.
    /// </summary>
    public HttpStatusCode StatusCode { get; } = statusCode;

    /// <summary>
    /// Whether the same query could succeed later, or on another server
    /// </summary>
    public bool IsTransient { get; } = isTransient;
}
