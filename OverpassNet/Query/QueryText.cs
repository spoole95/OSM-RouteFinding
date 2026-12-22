using System.Text;
using System.Text.RegularExpressions;

namespace OverpassNet.Query;

internal static class QueryText
{
    private static readonly Regex LeadingComments = new(@"\A(?>\s+|//[^\n]*|/\*.*?\*/)*", RegexOptions.Singleline);
    private static readonly Regex Settings = new(@"\G(?>\s*\[[^\]]*\])+");
    private static readonly Regex OutputSetting = new(@"\[\s*out\s*:[^\]]*\]");

    /// <summary>
    /// Make a query return json whatever output format it asks for, as that is the only one that can be read
    /// </summary>
    public static string WithJsonOutput(string query)
    {
        const string json = "[out:json]";
        var start = LeadingComments.Match(query).Length;

        //Queries in the XML syntax set the output format differently
        if (start < query.Length && query[start] == '<')
        {
            return query;
        }

        //Settings are only allowed in the first statement, e.g. [timeout:60][bbox:1,2,3,4];
        var settings = Settings.Match(query, start);
        if (!settings.Success)
        {
            return query.Insert(start, json + ";");
        }

        return OutputSetting.IsMatch(settings.Value)
            ? query[..start] + OutputSetting.Replace(settings.Value, json) + query[(start + settings.Length)..]
            : query.Insert(start, json);
    }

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
