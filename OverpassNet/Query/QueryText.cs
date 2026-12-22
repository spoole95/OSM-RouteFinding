using System.Text;

namespace OverpassNet.Query;

internal static class QueryText
{
    /// <summary>
    /// Escape text for use inside a double quoted Overpass QL string
    /// </summary>
    public static string Escape(string text) => text.Replace("\\", "\\\\").Replace("\"", "\\\"");

    /// <summary>
    /// Escape text to be matched literally by the POSIX extended regular expressions Overpass uses.
    /// Regex.Escape is not suitable, it also escapes characters such as spaces which POSIX does not define.
    /// </summary>
    public static string EscapeRegex(string text)
    {
        var result = new StringBuilder();
        foreach (var c in text)
        {
            if (@"\.[]()*+?{}|^$".Contains(c))
            {
                result.Append('\\');
            }
            result.Append(c);
        }
        return result.ToString();
    }
}
