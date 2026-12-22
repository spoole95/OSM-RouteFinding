using OverpassNet.Entities;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace OverpassNet.Query;

internal static class QueryText
{
    /// <summary>
    /// Format a number the same whatever the current culture, to the 7 decimal places OpenStreetMap stores (about 1cm)
    /// </summary>
    public static string Format(double number)
    {
        if (!double.IsFinite(number))
        {
            throw new ArgumentOutOfRangeException(nameof(number), number, "Must be a normal number");
        }
        return number.ToString("0.#######", CultureInfo.InvariantCulture);
    }

    public static string Format(BoundingBox box)
    {
        if (box.South > box.North)
        {
            throw new ArgumentException($"South ({box.South}) is above north ({box.North}), check latitude and longitude are the right way round", nameof(box));
        }
        return $"{Format(box.South)},{Format(box.West)},{Format(box.North)},{Format(box.East)}";
    }

    public static string Format(DateTimeOffset date) =>
        date.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);

    public static string Quote(string text) => $"\"{Escape(text)}\"";

    /// <summary>
    /// Check a set name, and add the dot used before it. Null is the default set, which is not named
    /// </summary>
    public static string SetName(string? name)
    {
        if (name == null)
        {
            return "";
        }
        return "." + Name(name);
    }

    /// <summary>
    /// Check a name that can't be quoted, so it can't add anything else to the query
    /// </summary>
    public static string Name(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!ValidName.IsMatch(name))
        {
            throw new ArgumentException($"\"{name}\" is not a valid name. Use letters, numbers and underscores, starting with a letter", nameof(name));
        }
        return name;
    }

    /// <summary>
    /// Quote a tag to set on a created element, except for the special ones that Overpass only recognises without quotes
    /// </summary>
    public static string CreatedTag(string tag) => tag switch
    {
        "::id" or "::geom" or "::" => tag,
        _ when tag.StartsWith("::", StringComparison.Ordinal) =>
            throw new ArgumentException($"\"{tag}\" is not a special tag. Use ::id, ::geom, or :: for every tag", nameof(tag)),
        _ => Quote(tag)
    };

    private static readonly Regex ValidName = new(@"\A[A-Za-z_][A-Za-z0-9_]*\z");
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
