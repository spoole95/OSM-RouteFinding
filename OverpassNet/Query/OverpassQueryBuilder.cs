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
///     .Ways(way => way.WithTag("highway", "primary", "secondary").InBox(52.46, -0.96, 52.50, -0.88))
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

    public OverpassQueryBuilder()
    {
    }

    private OverpassQueryBuilder(bool isBlock)
    {
        _isBlock = isBlock;
    }

    #region Settings

    /// <summary>
    /// How long the server may spend on the query, 180 seconds if not set. <c>[timeout:60]</c>
    /// </summary>
    /// <remarks>
    /// This doesn't change how long your app waits, which is <see cref="HttpClient.Timeout"/> (100 seconds by default).
    /// Asking for less can get a busy server to accept the query sooner.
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
    /// How much memory the server may use for the query, 512MB if not set. <c>[maxsize:1073741824]</c>
    /// </summary>
    public OverpassQueryBuilder WithMaxMemory(long bytes)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bytes);
        return AddSetting($"[maxsize:{bytes}]");
    }

    /// <summary>
    /// Only look inside a box, for every step that selects elements without a location of its own. <c>[bbox:south,west,north,east]</c>
    /// </summary>
    public OverpassQueryBuilder WithinBox(BoundingBox box) => AddSetting($"[bbox:{Format(box)}]");

    /// <inheritdoc cref="WithinBox(BoundingBox)"/>
    public OverpassQueryBuilder WithinBox(double south, double west, double north, double east) =>
        WithinBox(new BoundingBox(south, west, north, east));

    /// <summary>
    /// Query the map as it was on a date. Needs a server that stores history. <c>[date:"2020-01-01T00:00:00Z"]</c>
    /// </summary>
    public OverpassQueryBuilder AsOf(DateTimeOffset date) => AddSetting($"[date:\"{Format(date)}\"]");

    #endregion

    #region Selecting elements

    /// <summary>
    /// Select nodes: single points, such as a bus stop, or a bend in a road. <c>node</c>
    /// </summary>
    /// <param name="filter">Which nodes to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Nodes(Action<ElementFilter> filter, string? into = null) => Select("node", filter, into);

    /// <summary>
    /// Select ways: lines and outlines, such as a road, river or building. <c>way</c>
    /// </summary>
    /// <remarks>
    /// Ways only have the ids of their nodes. To get positions too, follow with <see cref="IncludeMembers"/>
    /// or output with <see cref="OutputGeometry.Full"/>.
    /// </remarks>
    /// <param name="filter">Which ways to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Ways(Action<ElementFilter> filter, string? into = null) => Select("way", filter, into);

    /// <summary>
    /// Select relations: groups of other elements, such as a bus route or county boundary. <c>rel</c>
    /// </summary>
    /// <param name="filter">Which relations to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Relations(Action<ElementFilter> filter, string? into = null) => Select("rel", filter, into);

    /// <summary>
    /// Select nodes, ways and relations. Useful for places, which can be mapped as any of them. <c>nwr</c>
    /// </summary>
    /// <param name="filter">Which elements to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder AllTypes(Action<ElementFilter> filter, string? into = null) => Select("nwr", filter, into);

    /// <summary>
    /// Select areas, to look inside with <see cref="ElementFilter.InArea"/>. <c>area</c>
    /// </summary>
    /// <remarks>
    /// Several places can share a name, so add other tags such as <c>admin_level</c>. When you know the id of a boundary
    /// relation, <see cref="ElementFilter.InAreaOfRelation"/> is simpler and exact.
    /// </remarks>
    /// <param name="filter">Which areas to select</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Areas(Action<ElementFilter> filter, string? into = null) => Select("area", filter, into);

    /// <summary>
    /// Select everything that surrounds a point, such as its town, county and country. <c>is_in(52.63,-1.13)</c>
    /// </summary>
    /// <remarks>Newer servers return closed ways as ways, and relations as areas</remarks>
    /// <param name="lat"></param>
    /// <param name="lon"></param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder AreasAt(double lat, double lon, string? into = null) =>
        AddStep($"is_in({Format(lat)},{Format(lon)}){Into(into)};");

    /// <summary>
    /// Get the areas made from the ways and relations in a set. <c>map_to_area</c>
    /// </summary>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder ToAreas(string? from = null, string? into = null) => AddStep($"{From(from)}map_to_area{Into(into)};");

    #endregion

    #region Following links

    /// <summary>
    /// Add everything the previous results are made of: the nodes of ways, and the members of relations. <c>(._;&gt;;)</c>
    /// </summary>
    /// <remarks>Needed to draw ways or find routes, unless you output with <see cref="OutputGeometry.Full"/></remarks>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder IncludeMembers(string? from = null, string? into = null) => Include(">", from, into);

    /// <summary>
    /// Add the ways and relations that contain the previous results. <c>(._;&lt;;)</c>
    /// </summary>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder IncludeParents(string? from = null, string? into = null) => Include("<", from, into);

    /// <summary>
    /// <b>Replace</b> the previous results with what they are made of: the nodes of ways, and the nodes and ways of relations.
    /// To keep them as well, use <see cref="IncludeMembers"/>. <c>&gt;</c>
    /// </summary>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="includeNestedRelations">Also follow relations inside relations. <c>&gt;&gt;</c></param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Members(string? from = null, bool includeNestedRelations = false, string? into = null) =>
        AddStep($"{From(from)}{(includeNestedRelations ? ">>" : ">")}{Into(into)};");

    /// <summary>
    /// <b>Replace</b> the previous results with the ways and relations that contain them.
    /// To keep them as well, use <see cref="IncludeParents"/>. <c>&lt;</c>
    /// </summary>
    /// <param name="from">Name of the set to use, or null for the previous results</param>
    /// <param name="includeNestedRelations">Also follow relations inside relations. <c>&lt;&lt;</c></param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Parents(string? from = null, bool includeNestedRelations = false, string? into = null) =>
        AddStep($"{From(from)}{(includeNestedRelations ? "<<" : "<")}{Into(into)};");

    #endregion

    #region Combining

    /// <summary>
    /// Combine the results of several steps, each element once. <c>(node[...]; way[...];)</c>
    /// </summary>
    /// <example>
    /// <code>
    /// .Union(any => any
    ///     .Nodes(node => node.WithTag("amenity", "pub").InBox(box))
    ///     .Ways(way => way.WithTag("tourism", "hotel").InBox(box)))
    /// </code>
    /// </example>
    /// <param name="steps">Steps to combine the results of</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Union(Action<OverpassQueryBuilder> steps, string? into = null) =>
        AddSteps(["(", .. Indent(Block(steps, nameof(steps))), $"){Into(into)};"]);

    /// <summary>
    /// Select elements, then take some away. <c>(way[...]; - way[...];)</c>
    /// </summary>
    /// <param name="steps">Selects the elements to start with</param>
    /// <param name="except">Selects the elements to take away</param>
    /// <param name="into">Name of the set to store them in, or null for the previous results</param>
    public OverpassQueryBuilder Difference(Action<OverpassQueryBuilder> steps, Action<OverpassQueryBuilder> except, string? into = null) =>
        AddSteps(["(", .. Indent(SingleStep(Block(steps, nameof(steps)))), "  -", .. Indent(SingleStep(Block(except, nameof(except)))), $"){Into(into)};"]);

    /// <summary>
    /// Use a stored set as the previous results, or inside a <see cref="Union"/> to add it. <c>.roads;</c>
    /// </summary>
    /// <param name="name">Name of the set</param>
    /// <param name="into">Name of the set to copy it to, or null for the previous results</param>
    public OverpassQueryBuilder Set(string name, string? into = null)
    {
        ArgumentNullException.ThrowIfNull(name);
        return AddStep($"{SetName(name)}->{(into == null ? "._" : SetName(into))};");
    }

    /// <summary>
    /// Run steps once for each element in a set, with only that element as the previous results. <c>foreach{...}</c>
    /// </summary>
    /// <param name="steps">Steps to run</param>
    /// <param name="from">Name of the set to go through, or null for the previous results</param>
    /// <param name="into">Name of the set to put each element in, or null for the previous results</param>
    public OverpassQueryBuilder ForEach(Action<OverpassQueryBuilder> steps, string? from = null, string? into = null) =>
        AddBlock($"foreach{SetName(from)}{Into(into)}", steps);

    /// <summary>
    /// Group a set by the value of an expression, and run steps once for each group. <c>for(t["highway"]){...}</c>
    /// </summary>
    /// <param name="expression">Overpass evaluator, sent as it is. Its value is <c>_.val</c> in expressions inside the steps</param>
    /// <param name="steps">Steps to run</param>
    /// <param name="from">Name of the set to group, or null for the previous results</param>
    /// <param name="into">Name of the set to put each group in, or null for the previous results</param>
    public OverpassQueryBuilder ForEachGroup(string expression, Action<OverpassQueryBuilder> steps, string? from = null, string? into = null) =>
        AddBlock($"for{SetName(from)}{Into(into)}({expression})", steps);

    /// <summary>
    /// Run steps only when an expression is true. <c>if(count(ways)&gt;0){...}else{...}</c>
    /// </summary>
    /// <param name="expression">Overpass evaluator, sent as it is</param>
    /// <param name="then">Steps to run when it is true</param>
    /// <param name="otherwise">Steps to run when it is not, or null for none</param>
    public OverpassQueryBuilder If(string expression, Action<OverpassQueryBuilder> then, Action<OverpassQueryBuilder>? otherwise = null)
    {
        List<string> lines = [$"if({expression}){{", .. Indent(Block(then, nameof(then)))];
        if (otherwise != null)
        {
            lines.AddRange(["}else{", .. Indent(Block(otherwise, nameof(otherwise)))]);
        }
        return AddSteps([.. lines, "};"]);
    }

    /// <summary>
    /// Repeat steps, adding what they find to the previous results, until nothing new is found.
    /// Such as following a river from one way to the next. <c>complete(100){...}</c>
    /// </summary>
    /// <param name="steps">Steps to repeat</param>
    /// <param name="maxRepeats">Most times to repeat, up to 4096</param>
    public OverpassQueryBuilder RepeatUntilComplete(Action<OverpassQueryBuilder> steps, int maxRepeats = 4096) =>
        AddBlock($"complete({maxRepeats})", steps);

    #endregion

    #region Calculating

    /// <summary>
    /// Create one element with values calculated from sets, such as a total length.
    /// Read it from <see cref="ElementCollection.Derived"/>. <c>make total length=sum(length())</c>
    /// </summary>
    /// <example><code>.Make("total", ("roads", "count(ways)"), ("metres", "sum(length())"))</code></example>
    /// <param name="type">Name for the type of element, using letters, numbers and underscores</param>
    /// <param name="values">Tag to put each value in, and an Overpass evaluator that is sent as it is</param>
    public OverpassQueryBuilder Make(string type, params (string Tag, string Expression)[] values) => AddStep($"make {Values(type, values)};");

    /// <summary>
    /// Replace each element with one that has values calculated from it.
    /// Read them from <see cref="ElementCollection.Derived"/>. <c>convert road name=t["name"]</c>
    /// </summary>
    /// <remarks>
    /// Tags starting with <c>::</c> are special: <c>::id</c> sets the id, <c>::geom</c> the geometry, and <c>::</c> every tag (<c>("::", "::")</c> copies them all).
    /// </remarks>
    /// <example><code>.Convert("road", ("::id", "id()"), ("name", "t[\"name\"]"), ("metres", "length()"))</code></example>
    /// <param name="type">Name for the type of element, using letters, numbers and underscores</param>
    /// <param name="values">Tag to put each value in, and an Overpass evaluator that is sent as it is</param>
    public OverpassQueryBuilder Convert(string type, params (string Tag, string Expression)[] values) => AddStep($"convert {Values(type, values)};");

    #endregion

    #region Output

    /// <summary>
    /// Return the previous results. Can be used more than once in a query. <c>out body qt;</c>
    /// </summary>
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

        var step = $"{From(from)}out " + detail switch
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

        _hasOutput = true;
        return AddStep($"{step}{(limit == null ? "" : $" {limit}")};");
    }

    /// <summary>
    /// Return how many elements are in the previous results, instead of the elements.
    /// Read it from <see cref="ElementCollection.Counts"/>. <c>out count;</c>
    /// </summary>
    /// <remarks>A quick way to check the size of a query before running it in full</remarks>
    /// <param name="from">Name of the set to count, or null for the previous results</param>
    public OverpassQueryBuilder OutputCount(string? from = null)
    {
        _hasOutput = true;
        return AddStep($"{From(from)}out count;");
    }

    #endregion

    /// <summary>
    /// Add any other Overpass statement, sent as it is including its semicolon
    /// </summary>
    public OverpassQueryBuilder Raw(string statement)
    {
        //It may include its own output, there is no way to tell without understanding it
        _hasOutput = true;
        return AddStep(statement);
    }

    /// <summary>
    /// Get the query as Overpass QL, such as to try it on https://overpass-turbo.eu
    /// </summary>
    /// <exception cref="InvalidOperationException">The query has no output</exception>
    public string Build()
    {
        if (!_hasOutput)
        {
            throw new InvalidOperationException($"The query wouldn't return anything, add {nameof(Output)}() after the steps that select elements");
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
        return AddStep($"{type}{elementFilter.Build()}{Into(into)};");
    }

    private OverpassQueryBuilder Include(string recurse, string? from, string? into)
    {
        var set = from == null ? "._" : SetName(from);
        return AddSteps(["(", $"  {set};", $"  {set} {recurse};", $"){Into(into)};"]);
    }

    private static string Values(string type, (string Tag, string Expression)[] values)
    {
        if (values.Length == 0)
        {
            throw new ArgumentException("At least one value is needed", nameof(values));
        }
        return $"{Name(type)} {string.Join(',', values.Select(x => $"{CreatedTag(x.Tag)}={x.Expression}"))}";
    }

    private static string From(string? set) => set == null ? "" : SetName(set) + " ";

    private static string Into(string? set) => set == null ? "" : "->" + SetName(set);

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
        _hasOutput |= block._hasOutput;
        return block._steps;
    }

    /// <summary>
    /// Overpass only allows one step on each side of a difference, so combine them if there are more
    /// </summary>
    private static List<string> SingleStep(List<string> lines) => lines.Count == 1 ? lines : ["(", .. Indent(lines), ");"];

    private OverpassQueryBuilder AddBlock(string start, Action<OverpassQueryBuilder> steps) =>
        AddSteps([start + "{", .. Indent(Block(steps, nameof(steps))), "};"]);

    private OverpassQueryBuilder AddSetting(string setting)
    {
        if (_isBlock)
        {
            throw new InvalidOperationException("Settings apply to the whole query, so can't be used inside another step");
        }
        _settings.Add(setting);
        return this;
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
