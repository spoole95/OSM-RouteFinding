using OverpassNet.Entities;
using OverpassNet.Query;
using OverpassNet.Tags;
using System.Reflection;

namespace OverpassNet.Tests;

public class TagTests
{
    public static IEnumerable<object[]> TagClasses => typeof(Tag).Assembly.GetTypes()
        .Where(x => x.Namespace == typeof(Tag).Namespace && x is { IsAbstract: true, IsSealed: true, IsPublic: true })
        .Select(x => new object[] { x });

    [Theory, MemberData(nameof(TagClasses))]
    public void NamedTags_ShouldMatchTheirNames(Type type)
    {
        var tags = type.GetProperties(BindingFlags.Public | BindingFlags.Static)
            .Where(x => x.PropertyType == typeof(Tag))
            .Select(x => (x.Name, Tag: (Tag)x.GetValue(null)!))
            .ToArray();

        Assert.NotEmpty(tags);
        Assert.All(tags, x => Assert.Equal(type.GetField("Key")!.GetValue(null), x.Tag.Key));
        Assert.All(tags, x => Assert.Equal(x.Name.ToLowerInvariant(), x.Tag.Value.Replace("_", "").Replace("-", "")));
        Assert.Equal(tags.Length, tags.Select(x => x.Tag).Distinct().Count());
    }

    [Fact]
    public void TagClasses_ShouldBeFound()
    {
        Assert.Contains(TagClasses, x => (Type)x[0] == typeof(Highway));
    }

    public static TheoryData<string, Action<ElementFilter>> Filters => new()
    {
        { """["highway"="primary"]""", x => x.WithTag(Highway.Primary) },
        { """["highway"~"^(primary|motorway_link)$"]""", x => x.WithTag(Highway.Primary, Highway.MotorwayLink) },
        { """["highway"~"^(motorway_link|trunk_link|primary_link|secondary_link|tertiary_link)$"]""", x => x.WithTag(Highway.LinkRoads) },
        { """["highway"~"^(primary|secondary)$"]""", x => x.WithTag(Highway.Primary | Highway.Secondary) },
        { """["highway"~"^(primary|secondary|tertiary)$"]""", x => x.WithTag(Highway.Primary | Highway.Secondary | Highway.Tertiary) },
        { """["highway"~"^(footway|path|cycleway|bridleway|steps|corridor|via_ferrata|pedestrian)$"]""", x => x.WithTag(Highway.Paths | Highway.Pedestrian) },
        { """["access"!~"^(private|no)$"]""", x => x.WithoutTag(Access.Private | Access.No) },
        { """["highway"~"^(footway|path|cycleway|bridleway|corridor|via_ferrata)$"]""", x => x.WithTag(Highway.Paths & ~Highway.Steps) },
        { """["highway"~"^(footway|path|cycleway|bridleway)$"]""", x => x.WithTag(Highway.Paths & ~(Highway.Steps | Highway.Corridor | Highway.ViaFerrata)) },
        { """["highway"!~"^(trunk_link|primary_link|secondary_link|tertiary_link)$"]""", x => x.WithoutTag(Highway.LinkRoads & ~Highway.MotorwayLink) },
        { """["highway"]""", x => x.WithTag(Highway.Key) },
        { """["access"!="private"]""", x => x.WithoutTag(Access.Private) },
        { """["access"!~"^(private|no)$"]""", x => x.WithoutTag(Access.Private, Access.No) },
        { """["shop"="e-cigarette"]""", x => x.WithTag(Shop.ECigarette) },
        { """["a"="\"b\""]""", x => x.WithTag(new Tag("a", "\"b\"")) }
    };

    [Theory, MemberData(nameof(Filters))]
    public void Filter_ShouldBuild(string expected, Action<ElementFilter> filter)
    {
        Assert.Equal($"[out:json];\nway{expected};", new OverpassQueryBuilder().Ways(filter).ToString());
    }

    [Fact]
    public void WithTag_DifferentKeys_ShouldThrow()
    {
        var error = Assert.Throws<ArgumentException>(() => new OverpassQueryBuilder().AllTypes(x => x.WithTag(Amenity.Pub, Tourism.Hotel)));

        Assert.Contains("amenity, tourism", error.Message);
        Assert.Throws<ArgumentException>(() => new OverpassQueryBuilder().AllTypes(x => x.WithTag(Amenity.Pub | Tourism.Hotel)));
    }

    [Fact]
    public void Or_ShouldCombineTagsAndGroups()
    {
        Assert.Equal([Highway.Primary, Highway.Secondary], Highway.Primary | Highway.Secondary);
        Assert.Equal([Highway.Track, .. Highway.Paths], Highway.Track | Highway.Paths);
        Assert.Equal([.. Highway.Roads, .. Highway.LinkRoads, Highway.LivingStreet, Highway.Service], Highway.ForCars);
        Assert.Equal(Highway.Roads, Highway.Roads | Highway.Primary);
        Assert.Equal("highway=primary | highway=secondary", (Highway.Primary | Highway.Secondary).ToString());
    }

    [Fact]
    public void WithTag_NoTags_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => new OverpassQueryBuilder().AllTypes(x => x.WithTag(Array.Empty<Tag>())));
        Assert.Throws<ArgumentException>(() => new OverpassQueryBuilder().AllTypes(x => x.WithTag(default(Tag))));
    }

    [Fact]
    public void AndNot_ShouldTakeTagsOut()
    {
        Assert.Equal(Highway.LinkRoads, Highway.ForCars & ~Highway.Roads & ~(Highway.LivingStreet | Highway.Service));
        Assert.Equal(Highway.Paths & ~Highway.Steps, ~Highway.Steps & Highway.Paths);
        Assert.Equal(Highway.Paths, Highway.Paths & ~Highway.Motorway);
        Assert.Equal([Highway.Track, Highway.Path], Highway.Track | (Highway.Path | Highway.Steps) & ~Highway.Steps);
        Assert.Empty(Highway.Steps & ~Highway.Steps);
    }

    [Fact]
    public void HasTag_ShouldCheckKeyAndValue()
    {
        var way = new Way(1) { Tags = new Dictionary<string, string> { ["highway"] = "footway" } };

        Assert.True(way.HasTag("highway"));
        Assert.True(way.HasTag(Highway.Footway));
        Assert.True(way.HasTag(Highway.Primary, Highway.Footway));
        Assert.True(way.HasTag(Highway.Paths));
        Assert.True(way.HasTag(Highway.Primary | Highway.Footway));
        Assert.True(way.HasTag(Railway.Rail | Highway.Footway));
        Assert.False(way.HasTag(Highway.Paths & ~Highway.Footway));
        Assert.False(way.HasTag("surface"));
        Assert.False(way.HasTag(Highway.Primary));
        Assert.False(way.HasTag(Railway.Rail));
        Assert.False(way.HasTag(Highway.ForCars));
        Assert.False(new Way(2).HasTag(Highway.Footway));
    }
}
