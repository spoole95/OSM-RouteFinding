using OverpassNet.Entities;
using OverpassNet.Tags;
using System.Text;
using static OverpassNet.Query.QueryText;

namespace OverpassNet.Query;

/// <summary>
/// Chooses which elements to select, used with methods such as <see cref="OverpassQueryBuilder.Ways"/>.
/// An element has to match every filter. To match any of several, use <see cref="OverpassQueryBuilder.Union"/>.
/// </summary>
/// <remarks>
/// Always limit where to look (such as <see cref="InBox(BoundingBox)"/> or <see cref="InArea"/>) or give ids.
/// Otherwise the server would search the whole planet and probably time out, so <see cref="OverpassQueryBuilder.Build"/>
/// throws an error unless you allow it with <see cref="Anywhere"/>.
/// </remarks>
public class ElementFilter
{
    private readonly StringBuilder _sets = new();
    private readonly StringBuilder _filters = new();

    internal ElementFilter()
    {
    }

    /// <summary>
    /// Whether anything stops this searching the whole planet, or that has been allowed
    /// </summary>
    internal bool IsLimited { get; private set; }

    internal string Build() => $"{_sets}{_filters}";

    #region Tags

    /// <summary>
    /// Has any one of these tags. They must all have the same key, for others use <see cref="OverpassQueryBuilder.Union"/>
    /// </summary>
    /// <remarks>In Overpass: <c>["highway"="primary"]</c> or <c>["highway"~"^(primary|secondary)$"]</c></remarks>
    /// <example><code>way.WithTag(Highway.Primary | Highway.Secondary)</code></example>
    public ElementFilter WithTag(params Tag[] anyOf) => WithTag((IEnumerable<Tag>)anyOf);

    /// <inheritdoc cref="WithTag(Tag[])"/>
    /// <example><code>way.WithTag(Highway.Paths | Highway.Pedestrian)</code></example>
    public ElementFilter WithTag(IEnumerable<Tag> anyOf)
    {
        var (key, values) = SplitTags(anyOf, nameof(anyOf));
        return WithTag(key, values);
    }

    /// <summary>
    /// Doesn't have any of these tags. They must all have the same key, for others use this more than once.
    /// Also matches elements without the key at all
    /// </summary>
    /// <remarks>In Overpass: <c>["access"!="private"]</c></remarks>
    /// <example><code>way.WithoutTag(Access.Private | Access.No)</code></example>
    public ElementFilter WithoutTag(params Tag[] noneOf) => WithoutTag((IEnumerable<Tag>)noneOf);

    /// <inheritdoc cref="WithoutTag(Tag[])"/>
    public ElementFilter WithoutTag(IEnumerable<Tag> noneOf)
    {
        var (key, values) = SplitTags(noneOf, nameof(noneOf));
        return WithoutTag(key, values);
    }

    /// <summary>
    /// Has a tag, with any value.
    /// </summary>
    /// <remarks>In Overpass: <c>["name"]</c></remarks>
    public ElementFilter WithTag(string key) => Add($"[{Quote(key)}]");

    /// <summary>
    /// Has a tag with exactly one of these values.
    /// </summary>
    /// <remarks>In Overpass: <c>["highway"="primary"]</c> or <c>["highway"~"^(primary|secondary)$"]</c></remarks>
    /// <example><code>way.WithTag("highway", "primary", "secondary")</code></example>
    public ElementFilter WithTag(string key, params string[] anyOf) => TagValues(key, anyOf, "=", "~");

    /// <summary>
    /// Doesn't have a tag.
    /// </summary>
    /// <remarks>In Overpass: <c>[!"name"]</c></remarks>
    public ElementFilter WithoutTag(string key) => Add($"[!{Quote(key)}]");

    /// <summary>
    /// Doesn't have a tag with any of these values. Also matches elements without the tag at all.
    /// </summary>
    /// <remarks>In Overpass: <c>["access"!="private"]</c></remarks>
    public ElementFilter WithoutTag(string key, params string[] noneOf) => TagValues(key, noneOf, "!=", "!~");

    /// <summary>
    /// Has a tag with a value matching a regular expression.
    /// </summary>
    /// <remarks>In Overpass: <c>["name"~"^North"]</c></remarks>
    /// <param name="key">Exact key of the tag</param>
    /// <param name="pattern">POSIX extended regular expression, so .NET features such as \d and lookaheads don't work. Matches any part of the value unless it has ^ and $</param>
    /// <param name="ignoreCase">Ignore upper and lower case</param>
    public ElementFilter WithTagMatching(string key, string pattern, bool ignoreCase = false) =>
        Add($"[{Quote(key)}~{Quote(pattern)}{IgnoreCase(ignoreCase)}]");

    /// <summary>
    /// Doesn't have a tag with a value matching a regular expression. Also matches elements without the tag at all.
    /// </summary>
    /// <remarks>In Overpass: <c>["name"!~"^North"]</c></remarks>
    /// <inheritdoc cref="WithTagMatching"/>
    public ElementFilter WithoutTagMatching(string key, string pattern, bool ignoreCase = false) =>
        Add($"[{Quote(key)}!~{Quote(pattern)}{IgnoreCase(ignoreCase)}]");

    /// <summary>
    /// Has any tag where both the key and value match regular expressions, such as a name in any language.
    /// </summary>
    /// <remarks>In Overpass: <c>[~"^name"~"Leicester"]</c></remarks>
    public ElementFilter WithAnyTagMatching(string keyPattern, string valuePattern, bool ignoreCase = false) =>
        Add($"[~{Quote(keyPattern)}~{Quote(valuePattern)}{IgnoreCase(ignoreCase)}]");

    #endregion

    #region Location

    /// <summary>
    /// At least partly inside a box. West can be greater than east, for a box that crosses the date line.
    /// </summary>
    /// <remarks>In Overpass: <c>(south,west,north,east)</c></remarks>
    public ElementFilter InBox(BoundingBox box) => AddLimit($"({Format(box)})");

    /// <inheritdoc cref="InBox(BoundingBox)"/>
    public ElementFilter InBox(double south, double west, double north, double east) => InBox(new BoundingBox(south, west, north, east));

    /// <summary>
    /// Within a distance of a point.
    /// </summary>
    /// <remarks>In Overpass: <c>(around:200,52.47,-0.92)</c></remarks>
    public ElementFilter Around(double metres, double lat, double lon) => AroundLine(metres, new Coordinate(lat, lon));

    /// <summary>
    /// Within a distance of a line through these points, such as a route, or of the point if there is only one.
    /// </summary>
    /// <remarks>In Overpass: <c>(around:200,52.47,-0.92,52.48,-0.91)</c></remarks>
    public ElementFilter AroundLine(double metres, params Coordinate[] line)
    {
        if (line.Length == 0)
        {
            throw new ArgumentException("At least one point is needed", nameof(line));
        }
        return AddLimit($"(around:{Distance(metres)},{string.Join(',', line.Select(x => Format(x)))})");
    }

    /// <summary>
    /// Within a distance of any element in a set.
    /// </summary>
    /// <remarks>In Overpass: <c>(around.pubs:200)</c></remarks>
    /// <param name="metres"></param>
    /// <param name="set">Name of the set, or null for the previous results</param>
    public ElementFilter AroundSet(double metres, string? set = null) => AddLimit($"(around{SetName(set)}:{Distance(metres)})");

    /// <summary>
    /// At least partly inside a polygon. It is closed automatically.
    /// </summary>
    /// <remarks>In Overpass: <c>(poly:"52.4 -0.9 52.5 -0.9 52.5 -0.8")</c></remarks>
    public ElementFilter InPolygon(params Coordinate[] corners)
    {
        if (corners.Length < 3)
        {
            throw new ArgumentException("At least three corners are needed", nameof(corners));
        }
        return AddLimit($"(poly:\"{string.Join(' ', corners.Select(x => Format(x, ' ')))}\")");
    }

    /// <summary>
    /// Inside any area in a set, found with <see cref="OverpassQueryBuilder.Areas"/>.
    /// </summary>
    /// <remarks>In Overpass: <c>(area.city)</c></remarks>
    /// <param name="set">Name of the set, or null for the previous results</param>
    public ElementFilter InArea(string? set = null) => AddLimit($"(area{SetName(set)})");

    /// <summary>
    /// Inside the area of a boundary relation, such as a county.
    /// </summary>
    /// <remarks>In Overpass: <c>(area:3608485220)</c></remarks>
    /// <param name="relationId">Id of the relation, as shown on openstreetmap.org</param>
    public ElementFilter InAreaOfRelation(long relationId)
    {
        //Overpass gives areas made from relations their own range of ids
        const long relationAreas = 3_600_000_000;
        return AddLimit($"(area:{relationAreas + relationId})");
    }

    /// <summary>
    /// The way or relation that forms the outline of each area in a set. Only for ways and relations.
    /// </summary>
    /// <remarks>In Overpass: <c>(pivot.city)</c></remarks>
    /// <param name="set">Name of the set, or null for the previous results</param>
    public ElementFilter OutlineOfArea(string? set = null) => AddLimit($"(pivot{SetName(set)})");

    /// <summary>
    /// Allow a search of the whole planet, which is an error otherwise. Only use this for rare tags, as it is slow and
    /// public servers are shared.
    /// </summary>
    /// <remarks>
    /// <see cref="OverpassQueryBuilder.WithinBox(BoundingBox)"/> and any other filters still apply.
    /// Adds nothing to the query in Overpass
    /// </remarks>
    /// <example><code>node.WithTag("man_made", "lighthouse").WithTag("height").Anywhere()</code></example>
    public ElementFilter Anywhere() => AddLimit("");

    #endregion

    #region Shape

    /// <summary>
    /// Is longer than a distance. Only for ways and relations.
    /// </summary>
    /// <remarks>In Overpass: <c>(if:length()&gt;500)</c></remarks>
    public ElementFilter LongerThan(double metres) => Add($"(if:length()>{Distance(metres)})");

    /// <summary>
    /// Is shorter than a distance. Only for ways and relations.
    /// </summary>
    /// <remarks>In Overpass: <c>(if:length()&lt;500)</c></remarks>
    public ElementFilter ShorterThan(double metres) => Add($"(if:length()<{Distance(metres)})");

    /// <summary>
    /// Ends where it starts, such as a building outline or roundabout. Only for ways.
    /// </summary>
    /// <remarks>In Overpass: <c>(if:is_closed())</c></remarks>
    public ElementFilter IsClosed() => Add("(if:is_closed())");

    #endregion

    #region Ids and sets

    /// <summary>
    /// Has one of these ids. Ids are only unique for each type of element.
    /// </summary>
    /// <remarks>In Overpass: <c>(id:1,2)</c></remarks>
    public ElementFilter WithId(params long[] ids)
    {
        if (ids.Length == 0)
        {
            throw new ArgumentException("At least one id is needed", nameof(ids));
        }
        return AddLimit($"(id:{string.Join(',', ids)})");
    }

    /// <summary>
    /// Is in a set stored earlier. Use it more than once for elements that are in all of the sets.
    /// </summary>
    /// <remarks>In Overpass: <c>way.a.b</c></remarks>
    public ElementFilter InSet(string set)
    {
        ArgumentNullException.ThrowIfNull(set);
        _sets.Append(SetName(set));
        IsLimited = true;
        return this;
    }

    #endregion

    #region Links between elements

    /// <summary>
    /// Is part of a way in a set. Only for nodes.
    /// </summary>
    /// <remarks>In Overpass: <c>node(w.roads)</c></remarks>
    /// <param name="set">Name of the set, or null for the previous results</param>
    public ElementFilter PartOfWays(string? set = null) => AddLimit($"(w{SetName(set)})");

    /// <summary>
    /// Is a member of a relation in a set.
    /// </summary>
    /// <remarks>In Overpass: <c>way(r.route:"forward")</c></remarks>
    /// <param name="set">Name of the set, or null for the previous results</param>
    /// <param name="role">Only members with this role, or null for any</param>
    public ElementFilter PartOfRelations(string? set = null, string? role = null) => AddLimit($"(r{SetName(set)}{Role(role)})");

    /// <summary>
    /// Contains a node in a set. Only for ways and relations.
    /// </summary>
    /// <remarks>In Overpass: <c>way(bn.stops)</c></remarks>
    /// <param name="set">Name of the set, or null for the previous results</param>
    /// <param name="role">For relations, only when the node has this role, or null for any</param>
    public ElementFilter ContainingNodes(string? set = null, string? role = null) => AddLimit($"(bn{SetName(set)}{Role(role)})");

    /// <summary>
    /// Contains a way in a set. Only for relations.
    /// </summary>
    /// <remarks>In Overpass: <c>rel(bw.roads)</c></remarks>
    /// <inheritdoc cref="ContainingNodes"/>
    public ElementFilter ContainingWays(string? set = null, string? role = null) => AddLimit($"(bw{SetName(set)}{Role(role)})");

    /// <summary>
    /// Contains a relation in a set. Only for relations.
    /// </summary>
    /// <remarks>In Overpass: <c>rel(br.routes)</c></remarks>
    /// <inheritdoc cref="ContainingNodes"/>
    public ElementFilter ContainingRelations(string? set = null, string? role = null) => AddLimit($"(br{SetName(set)}{Role(role)})");

    /// <summary>
    /// Is part of a number of the ways in a set. Only for nodes.
    /// </summary>
    /// <remarks>In Overpass: <c>node(way_cnt.roads:2-)</c></remarks>
    /// <param name="minimum"></param>
    /// <param name="maximum">Null for no maximum</param>
    /// <param name="set">Name of the set, or null for the previous results</param>
    public ElementFilter PartOfWayCount(int minimum, int? maximum = null, string? set = null) =>
        AddLimit($"(way_cnt{SetName(set)}:{Range(minimum, maximum)})");

    /// <summary>
    /// Is joined to other nodes by a number of sections of the ways in a set. Only for nodes.
    /// Three or more is a junction, and one is a dead end.
    /// </summary>
    /// <remarks>In Overpass: <c>node(way_link.roads:3-)</c></remarks>
    /// <inheritdoc cref="PartOfWayCount"/>
    public ElementFilter WithWayLinks(int minimum, int? maximum = null, string? set = null) =>
        AddLimit($"(way_link{SetName(set)}:{Range(minimum, maximum)})");

    #endregion

    #region Changes. These need a server that stores metadata

    /// <summary>
    /// Last changed after a date. Needs a server that stores metadata.
    /// </summary>
    /// <remarks>In Overpass: <c>(newer:"2026-01-01T00:00:00Z")</c></remarks>
    public ElementFilter ChangedSince(DateTimeOffset date) => Add($"(newer:\"{Format(date)}\")");

    /// <summary>
    /// Changed at any time between two dates. Needs a server that stores history.
    /// </summary>
    /// <remarks>In Overpass: <c>(changed:"2026-01-01T00:00:00Z","2026-02-01T00:00:00Z")</c></remarks>
    public ElementFilter ChangedBetween(DateTimeOffset from, DateTimeOffset to) => Add($"(changed:\"{Format(from)}\",\"{Format(to)}\")");

    /// <summary>
    /// Last changed by one of these users. Needs a server that stores metadata.
    /// </summary>
    /// <remarks>In Overpass: <c>(user:"name")</c></remarks>
    public ElementFilter LastChangedBy(params string[] userNames)
    {
        if (userNames.Length == 0)
        {
            throw new ArgumentException("At least one user is needed", nameof(userNames));
        }
        return Add($"(user:{string.Join(',', userNames.Select(Quote))})");
    }

    /// <summary>
    /// Last changed by one of these users, by id. Needs a server that stores metadata.
    /// </summary>
    /// <remarks>In Overpass: <c>(uid:1)</c></remarks>
    public ElementFilter LastChangedBy(params long[] userIds)
    {
        if (userIds.Length == 0)
        {
            throw new ArgumentException("At least one user is needed", nameof(userIds));
        }
        return Add($"(uid:{string.Join(',', userIds)})");
    }

    #endregion

    /// <summary>
    /// Add a filter written in Overpass QL, including its brackets, for anything without a method of its own.
    /// <b>Never include text from users, even with $"...".</b> It is sent as it is, so they could change the query.
    /// The other methods are safe
    /// </summary>
    /// <example><code>way.Raw("(if:count_tags() > 5)")</code></example>
    public ElementFilter Raw(string filter) => AddLimit(filter); //It may be a location, there is no way to tell without understanding it

    private static (string Key, string[] Values) SplitTags(IEnumerable<Tag> tags, string name)
    {
        ArgumentNullException.ThrowIfNull(tags, name);
        var keys = tags.Select(x => x.Key).Distinct().ToArray();
        return keys switch
        {
            [{ Length: > 0 } key] => (key, tags.Select(x => x.Value).ToArray()),
            { Length: > 1 } => throw new ArgumentException($"All of the tags must have the same key, but there are: {string.Join(", ", keys)}", name),
            _ => throw new ArgumentException("At least one tag with a key is needed", name)
        };
    }

    private ElementFilter TagValues(string key, string[] values, string equals, string matches)
    {
        if (values.Length == 0)
        {
            throw new ArgumentException("At least one value is needed", nameof(values));
        }

        //Overpass can't compare with an empty value, and separate filters are combined with AND,
        //so both an empty value and alternatives need a regular expression
        return values is [{ Length: > 0 } value]
            ? Add($"[{Quote(key)}{equals}{Quote(value)}]")
            : Add($"[{Quote(key)}{matches}{Quote($"^({string.Join('|', values.Select(EscapeRegex))})$")}]");
    }

    private static string IgnoreCase(bool ignoreCase) => ignoreCase ? ",i" : "";

    private static string Role(string? role) => role == null ? "" : ":" + Quote(role);

    private static string Range(int minimum, int? maximum) => $"{minimum}-{maximum}";

    private ElementFilter Add(string filter)
    {
        _filters.Append(filter);
        return this;
    }

    /// <summary>
    /// Add a filter that is enough to stop the server searching the whole planet
    /// </summary>
    private ElementFilter AddLimit(string filter)
    {
        IsLimited = true;
        return Add(filter);
    }
}
