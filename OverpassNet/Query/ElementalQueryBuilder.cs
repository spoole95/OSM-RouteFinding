using OverpassNet.Extensions;
using OverpassNet.Tags;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OverpassNet.Query;
public class ElementalQueryBuilder : OverpassQueryBuilder
{
    internal ElementalQueryBuilder()
    {
    }

    public OverpassQueryBuilder WithTag(string tagType)
    {
        //insert before the last element
        QueryBlocks.Insert(QueryBlocks.Count - 1, $"[\"{QueryText.Escape(tagType)}\"]");
        return this;
    }

    public OverpassQueryBuilder WithTag(string tagType, string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            //Empty values are not possible by equality, using regular expression
            QueryBlocks.Insert(QueryBlocks.Count - 1, $"[\"{QueryText.Escape(tagType)}\"~\"^$\"]");
        }
        else
        {
            QueryBlocks.Insert(QueryBlocks.Count - 1, $"[\"{QueryText.Escape(tagType)}\"=\"{QueryText.Escape(value)}\"]");
        }
        return this;
    }

    public OverpassQueryBuilder WithTags(Dictionary<string, string> tags)
    {
        foreach (var tag in tags)
        {
            WithTag(tag.Key, tag.Value);
        }
        return this;
    }

    /// <summary>
    /// Match elements that have every tag, with any one of the values listed for it
    /// </summary>
    public OverpassQueryBuilder WithTags(Dictionary<string, List<string>> tags)
    {
        foreach (var tag in tags)
        {
            if (tag.Value.Count == 1)
            {
                WithTag(tag.Key, tag.Value[0]);
            }
            else if (tag.Value.Count > 1)
            {
                //Separate filters are combined with AND, so alternatives have to be a single regular expression
                var pattern = $"^({string.Join('|', tag.Value.Select(QueryText.EscapeRegex))})$";
                QueryBlocks.Insert(QueryBlocks.Count - 1, $"[\"{QueryText.Escape(tag.Key)}\"~\"{QueryText.Escape(pattern)}\"]");
            }
        }
        return this;
    }

    //public OverpassQueryBuilder WithTag(Highway highwayFlags)
    //{
    //    var tags = highwayFlags.GetIndividualFlags();

    //    foreach(var tag in tags)
    //    {
    //        WithTag("highway", tag);
    //    }

    //    return this;
    //}

}
