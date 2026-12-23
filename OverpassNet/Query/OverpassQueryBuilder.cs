using OverpassNet.Entities;
using static OverpassNet.Query.QueryText;

namespace OverpassNet.Query;

/// <summary>
/// Builds a query for <see cref="OverpassClient.GetAsync(OverpassQueryBuilder, CancellationToken)"/>.
/// </summary>
/// <remarks>
/// <para>A query is a list of steps, run in order. Each step replaces the <b>previous results</b> with its own, unless it
/// is given a set name to store them in with <c>into</c>. Later steps can use a stored set by name.</para>
/// <para>Nothing is returned until an <see cref="Output"/> step, which returns the previous results.</para>
/// </remarks>
/// <example>
/// All main roads in a box, with the nodes needed to draw them or find a route:
/// <code>
/// var query = new OverpassQueryBuilder()
///     .Ways(way => way.WithTag(Highway.Primary | Highway.Secondary).InBox(52.46, -0.96, 52.50, -0.88))
///     .IncludeMembers()
///     .Output();
/// </code>
/// </example>
public class OverpassQueryBuilder
{
    private readonly List<string> _settings = [];
    private readonly List<string> _steps = [];
    private readonly bool _isBlock;
    private bool _hasOutput;
    private bool _hasResults;
    private bool _hasBox;
    private string? _unlimitedStep;

    public OverpassQueryBuilder()
    {
    }

    private OverpassQueryBuilder(bool isBlock)
    {
        _isBlock = isBlock;
    }

    #region Settings

    /// <summary>
    /// How long the server may spend on the query, 180 seconds if not set.
    /// </summary>
    /// <remarks>
    /// This doesn't change how long your app waits, which is <see cref="HttpClient.Timeout"/> (100 seconds by default).
    /// Asking for less can get a busy server to accept the query sooner.
    /// <para>In Overpass: <c>[timeout:60]</c></para>
    /// </remarks>
    public OverpassQueryBuilder WithTimeout(TimeSpan timeout)
    {
        if (timeout < TimeSpan.FromSeconds(1))
        {
            throw new ArgumentOutOfRangeException(nameof(timeout), timeout, "Must be at least one second");
        }
        return AddSetting($"[timeout:{(long)Math.Ceiling(timeout.TotalSeconds)}]");
    }

    /// <summary>
    /// How much memory the server may use for the query, 512MB if not set.
    /// </summary>
    /// <remarks>In Overpass: <c>[maxsize:1073741824]</c></remarks>
    public OverpassQueryBuilder WithMaxMemory(long bytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bytes);
        return AddSetting($"[maxsize:{bytes}]");
    }

    /// <summary>
    /// Only look inside a box, for every step that selects elements without a location of its own.
    /// </summary>
    /// <remarks>In Overpass: <c>[bbox:south,west,north,east]</c></remarks>
    public OverpassQueryBuilder WithinBox(BoundingBox box)
    {
        AddSetting($"[bbox:{Format(box)}]");
        _hasBox = true;
        return this;
    }

    /// <inheritdoc cref="WithinBox(BoundingBox)"/>
    public OverpassQueryBuilder WithinBox(double south, double west, double north, double east) =>
        WithinBox(new BoundingBox(south, west, north, east));

    /// <summary>
    /// Query the map as it was on a date. Needs a server that stores history.
    /// </summary>
    /// <remarks>In Overpass: <c>[date:"2020-01-01T00:00:00Z"]</c></remarks>
    public OverpassQueryBuilder AsOf(DateTimeOffset date) => AddSetting($"[date:\"{Format(date)}\"]");

    #endregion

    #region Selecting elements

    /// <summary>
    /// Select nodes: single points, such as a bus stop, or a bend in a road.
    /// </summary>
    /// <remarks>In Overpass: <c>node</c></remarks>
    /// <param name="filter">Which nodes to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Nodes(Action<ElementFilter> filter, string? into = null) => Select("node", filter, into);

    /// <summary>
    /// Select ways: lines and outlines, such as a road, river or building.
    /// </summary>
    /// <remarks>
    /// Ways only have the ids of their nodes. To get positions too, follow with <see cref="IncludeMembers"/>
    /// or output with <see cref="OutputGeometry.Full"/>.
    /// <para>In Overpass: <c>way</c></para>
    /// </remarks>
    /// <param name="filter">Which ways to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Ways(Action<ElementFilter> filter, string? into = null) => Select("way", filter, into);

    /// <summary>
    /// Select relations: groups of other elements, such as a bus route or county boundary.
    /// </summary>
    /// <remarks>In Overpass: <c>rel</c></remarks>
    /// <param name="filter">Which relations to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Relations(Action<ElementFilter> filter, string? into = null) => Select("rel", filter, into);

    /// <summary>
    /// Select nodes, ways and relations. Useful for places, which can be mapped as any of them.
    /// </summary>
    /// <remarks>In Overpass: <c>nwr</c></remarks>
    /// <param name="filter">Which elements to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder AllTypes(Action<ElementFilter> filter, string? into = null) => Select("nwr", filter, into);

    /// <summary>
    /// Select areas, to look inside with <see cref="ElementFilter.InArea"/>.
    /// </summary>
    /// <remarks>
    /// Several places can share a name, so add other tags such as <c>admin_level</c>. When you know the id of a boundary
    /// relation, <see cref="ElementFilter.InAreaOfRelation"/> is simpler and exact.
    /// <para>In Overpass: <c>area</c></para>
    /// </remarks>
    /// <param name="filter">Which areas to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Areas(Action<ElementFilter> filter, string? into = null) => Select("area", filter, into);

    /// <summary>
    /// Select everything that surrounds a point, such as its town, county and country.
    /// </summary>
    /// <remarks>Newer servers return closed ways as ways, and relations as areas. In Overpass: <c>is_in(52.63,-1.13)</c></remarks>
    /// <param name="lat"></param>
    /// <param name="lon"></param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder AreasAt(double lat, double lon, string? into = null) =>
        AddStep($"is_in({Latitude(lat)},{Longitude(lon)}){Into(into)};");

    /// <summary>
    /// Get the areas made from the ways and relations in a set.
    /// </summary>
    /// <remarks>In Overpass: <c>map_to_area</c></remarks>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder ToAreas(string? from = null, string? into = null) => AddStep($"{Input(from)}map_to_area{Into(into)};");

    #endregion

    #region Following links

    /// <summary>
    /// Add everything the previous results are made of: the nodes of ways, and the members of relations.
    /// </summary>
    /// <remarks>Needed to draw ways or find routes, unless you output with <see cref="OutputGeometry.Full"/>. In Overpass: <c>(._;&gt;;)</c></remarks>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder IncludeMembers(string? from = null, string? into = null) => Include(">", from, into);

    /// <summary>
    /// Add the ways and relations that contain the previous results.
    /// </summary>
    /// <remarks>In Overpass: <c>(._;&lt;;)</c></remarks>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder IncludeParents(string? from = null, string? into = null) => Include("<", from, into);

    /// <summary>
    /// <b>Replace</b> the previous results with what they are made of: the nodes of ways, and the nodes and ways of relations.
    /// To keep them as well, use <see cref="IncludeMembers"/>.
    /// </summary>
    /// <remarks>In Overpass: <c>&gt;</c></remarks>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="includeNestedRelations">Also follow relations inside relations. <c>&gt;&gt;</c></param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Members(string? from = null, bool includeNestedRelations = false, string? into = null) =>
        AddStep($"{Input(from)}{(includeNestedRelations ? ">>" : ">")}{Into(into)};");

    /// <summary>
    /// <b>Replace</b> the previous results with the ways and relations that contain them.
    /// To keep them as well, use <see cref="IncludeParents"/>.
    /// </summary>
    /// <remarks>In Overpass: <c>&lt;</c></remarks>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="includeNestedRelations">Also follow relations inside relations. <c>&lt;&lt;</c></param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Parents(string? from = null, bool includeNestedRelations = false, string? into = null) =>
        AddStep($"{Input(from)}{(includeNestedRelations ? "<<" : "<")}{Into(into)};");

    #endregion

    #region Combining

    /// <summary>
    /// Add the results of other steps to the previous results, each element once.
    /// </summary>
    /// <remarks>In Overpass: <c>(._; way[...];)</c></remarks>
    /// <example>
    /// <code>
    /// .Nodes(node => node.WithTag(Amenity.Pub).InBox(box))
    /// .Union(other => other.Ways(way => way.WithTag(Tourism.Hotel).InBox(box)))
    /// </code>
    /// </example>
    /// <param name="other">Steps to add the results of. The results of every step are added, not only the last</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Union(Action<OverpassQueryBuilder> other, string? into = null)
    {
        //Without results of its own, the previous results inside a block would be those from outside it
        List<string> previous = _hasResults ? ["  ._;"] : [];
        return AddSteps(["(", .. previous, .. Indent(Block(other, nameof(other))), $"){Into(into)};"]);
    }

    /// <summary>
    /// Take the results of other steps away from the previous results.
    /// </summary>
    /// <remarks>In Overpass: <c>(._; - way[...];)</c></remarks>
    /// <example>
    /// <code>
    /// .Ways(way => way.WithTag("highway").InBox(box))
    /// .Except(other => other.Ways(way => way.WithTag(Highway.Footway).InBox(box)))
    /// </code>
    /// </example>
    /// <param name="other">Steps that select what to take away. The results of every step are used, not only the last</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    /// <exception cref="InvalidOperationException">There are no previous results</exception>
    public OverpassQueryBuilder Except(Action<OverpassQueryBuilder> other, string? into = null)
    {
        if (!_hasResults)
        {
            throw new InvalidOperationException($"There is nothing to take away from. Select elements before {nameof(Except)}()");
        }
        return AddSteps(["(", "  ._;", "  -", .. Indent(SingleStep(Block(other, nameof(other)))), $"){Into(into)};"]);
    }

    /// <summary>
    /// Use a stored set as the previous results, or inside <see cref="Union"/> or <see cref="Except"/>.
    /// </summary>
    /// <remarks>In Overpass: <c>.roads;</c></remarks>
    /// <param name="name">Name of the set</param>
    public OverpassQueryBuilder From(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        _hasResults = true;
        return AddStep($"{SetName(name)}->._;");
    }

    #endregion

    #region Output

    /// <summary>
    /// Return the previous results. Can be used more than once in a query.
    /// </summary>
    /// <remarks>In Overpass: <c>out body qt;</c></remarks>
    /// <param name="detail">Which details of each element to return</param>
    /// <param name="geometry">Positions to add to ways and relations</param>
    /// <param name="order">Order to return the elements in</param>
    /// <param name="limit">Most elements to return, or null for all</param>
    /// <param name="within">With <see cref="OutputGeometry.Full"/>, only return positions inside this box</param>
    /// <param name="from">Name of the set to return, or null for the previous results</param>
    public OverpassQueryBuilder Output(
        OutputDetail detail = OutputDetail.Body,
        OutputGeometry geometry = OutputGeometry.None,
        OutputOrder order = OutputOrder.Location,
        int? limit = null,
        BoundingBox? within = null,
        string? from = null)
    {
        if (within != null && geometry != OutputGeometry.Full)
        {
            throw new ArgumentException($"Only applies to {nameof(OutputGeometry)}.{nameof(OutputGeometry.Full)}", nameof(within));
        }
        if (limit < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(limit), limit, "Must be at least one");
        }

        var step = $"{Input(from)}out " + detail switch
        {
            OutputDetail.Body => "body",
            OutputDetail.Ids => "ids",
            OutputDetail.Skeleton => "skel",
            OutputDetail.Tags => "tags",
            OutputDetail.Metadata => "meta",
            _ => throw new ArgumentOutOfRangeException(nameof(detail), detail, null)
        };
        step += geometry switch
        {
            OutputGeometry.None => "",
            OutputGeometry.Center => " center",
            OutputGeometry.Bounds => " bb",
            OutputGeometry.Full => within is { } box ? $" geom({Format(box)})" : " geom",
            _ => throw new ArgumentOutOfRangeException(nameof(geometry), geometry, null)
        };
        step += order switch
        {
            OutputOrder.Location => " qt",
            OutputOrder.Id => " asc",
            _ => throw new ArgumentOutOfRangeException(nameof(order), order, null)
        };

        return AddOutput($"{step}{(limit == null ? "" : $" {limit}")};");
    }

    /// <summary>
    /// Return how many elements are in the previous results, instead of the elements.
    /// Read it from <see cref="ElementCollection.Counts"/>.
    /// </summary>
    /// <remarks>A quick way to check the size of a query before running it in full. In Overpass: <c>out count;</c></remarks>
    /// <param name="from">Name of the set to count, or null for the previous results</param>
    public OverpassQueryBuilder OutputCount(string? from = null)
    {
        return AddOutput($"{Input(from)}out count;");
    }

    /// <summary>
    /// Return the total length of the ways and relations in the previous results, instead of the elements.
    /// Read it from <see cref="ElementCollection.TotalLengths"/>.
    /// </summary>
    /// <remarks>In Overpass: <c>make total_length metres=sum(length()); out;</c></remarks>
    /// <param name="from">Name of the set to measure, or null for the previous results</param>
    public OverpassQueryBuilder OutputTotalLength(string? from = null)
    {
        //Stored in a set, so the previous results can still be used
        const string type = ElementCollection.TotalLengthType;
        var set = from == null ? "" : SetName(from)[1..] + ".";
        return AddOutput($"make {type} metres={set}sum(length())->.{type};").AddOutput($".{type} out tags;");
    }

    #endregion

    /// <summary>
    /// Add a statement written in Overpass QL, including its semicolon, for anything without a method of its own.
    /// <b>Never include text from users, even with $"...".</b> It is sent as it is, so they could change the query.
    /// The other methods are safe
    /// </summary>
    public OverpassQueryBuilder Raw(string statement)
    {
        //It may include its own output or results, there is no way to tell without understanding it
        _hasOutput = true;
        _hasResults = true;
        return AddStep(statement);
    }

    /// <summary>
    /// Get the query as Overpass QL, such as to try it on https://overpass-turbo.eu
    /// </summary>
    /// <exception cref="InvalidOperationException">The query has no output, or would search the whole planet</exception>
    public string Build()
    {
        if (!_hasOutput)
        {
            throw new InvalidOperationException($"The query wouldn't return anything, add {nameof(Output)}() after the steps that select elements");
        }
        if (_unlimitedStep != null && !_hasBox)
        {
            throw new InvalidOperationException($"This step would search the whole planet: {_unlimitedStep} " +
                $"Limit where it looks, such as with {nameof(ElementFilter.InBox)}(), or the whole query with {nameof(WithinBox)}(). " +
                $"To allow it, add {nameof(ElementFilter.Anywhere)}()");
        }
        return ToString();
    }

    /// <summary>
    /// Get the query so far as Overpass QL, even if it isn't finished
    /// </summary>
    public override string ToString() => $"[out:json]{string.Concat(_settings)};\n{string.Join('\n', _steps)}";

    private OverpassQueryBuilder Select(string type, Action<ElementFilter> filter, string? into)
    {
        ArgumentNullException.ThrowIfNull(filter);
        var elementFilter = new ElementFilter();
        filter(elementFilter);
        var step = $"{type}{elementFilter.Build()}{Into(into)};";

        //Areas are normally found by name, and there are far fewer of them than other elements
        if (!elementFilter.IsLimited && type != "area")
        {
            _unlimitedStep ??= step;
        }
        return AddStep(step);
    }

    private OverpassQueryBuilder Include(string recurse, string? from, string? into)
    {
        var set = from == null ? "._" : SetName(from);
        return AddSteps(["(", $"  {set};", $"  {set} {recurse};", $"){Into(into)};"]);
    }

    private static string Input(string? set) => set == null ? "" : SetName(set) + " ";

    /// <summary>
    /// Where a step puts its results
    /// </summary>
    private string Into(string? set)
    {
        _hasResults |= set == null;
        return set == null ? "" : "->" + SetName(set);
    }

    private static IEnumerable<string> Indent(IEnumerable<string> lines) => lines.Select(x => "  " + x);

    private List<string> Block(Action<OverpassQueryBuilder> steps, string name)
    {
        ArgumentNullException.ThrowIfNull(steps, name);
        var block = new OverpassQueryBuilder(isBlock: true);
        steps(block);
        if (block._steps.Count == 0)
        {
            throw new ArgumentException("At least one step is needed", name);
        }
        _unlimitedStep ??= block._unlimitedStep;
        return block._steps;
    }

    /// <summary>
    /// Overpass only allows one step on each side of a difference, so combine them if there are more
    /// </summary>
    private static List<string> SingleStep(List<string> lines) => lines.Count == 1 ? lines : ["(", .. Indent(lines), ");"];

    private OverpassQueryBuilder AddSetting(string setting)
    {
        if (_isBlock)
        {
            throw new InvalidOperationException("Settings apply to the whole query, so can't be used inside another step");
        }
        _settings.Add(setting);
        return this;
    }

    private OverpassQueryBuilder AddOutput(string step)
    {
        if (_isBlock)
        {
            throw new InvalidOperationException("Output can't be used inside another step");
        }
        _hasOutput = true;
        return AddStep(step);
    }

    private OverpassQueryBuilder AddStep(string step)
    {
        _steps.Add(step);
        return this;
    }

    private OverpassQueryBuilder AddSteps(IEnumerable<string> steps)
    {
        _steps.AddRange(steps);
        return this;
    }
}
