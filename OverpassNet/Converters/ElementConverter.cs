using OverpassNet.Entities;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace OverpassNet.Converters;

/// <summary>
/// Reads and writes each element as the class for its type
/// </summary>
internal class ElementConverter : JsonConverter<Element>
{
    public override Element? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var type = ReadType(reader);

        switch (type)
        {
            case "node":
                return JsonSerializer.Deserialize<Node>(ref reader, options);
            case "way":
                return JsonSerializer.Deserialize<Way>(ref reader, options);
            case "relation":
                return JsonSerializer.Deserialize<Relation>(ref reader, options);
            case "area":
                return JsonSerializer.Deserialize<Area>(ref reader, options);
            case "count":
                return JsonSerializer.Deserialize<ElementCount>(ref reader, options);
            default:
                //Queries can create elements with any type name
                var derived = JsonSerializer.Deserialize<DerivedElement>(ref reader, options);
                derived!.DerivedType = type;
                return derived;
        }
    }

    public override void Write(Utf8JsonWriter writer, Element value, JsonSerializerOptions options)
    {
        if (value is DerivedElement derived)
        {
            var json = JsonSerializer.SerializeToNode(derived, options)!.AsObject();
            json["type"] = JsonValue.Create(derived.DerivedType);
            json.WriteTo(writer);
            return;
        }

        JsonSerializer.Serialize(writer, value, value.GetType(), options);
    }

    /// <summary>
    /// Find the type without moving the caller's reader, which is copied. It is normally the first property
    /// </summary>
    private static string ReadType(Utf8JsonReader reader)
    {
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            var isType = reader.ValueTextEquals("type"u8);
            reader.Read();
            if (isType)
            {
                return reader.GetString() ?? throw new JsonException("The type of an element is null");
            }
            reader.Skip();
        }

        throw new JsonException("The type property is necessary for all Elements");
    }
}
