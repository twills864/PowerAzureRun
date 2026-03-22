using Newtonsoft.Json;

namespace PowerAzureRun.Shared.Util;

public static class LinkCoupler
{
    public const char DecoupleSeparator = (char)1; // Character that can't be represented in URL or file path
    public static string Couple(IEnumerable<string?> urls) => string.Join(DecoupleSeparator, urls.Where(url => !string.IsNullOrWhiteSpace(url)));
    public static string[] Decouple(string url) => url!.Split(DecoupleSeparator, StringSplitOptions.RemoveEmptyEntries);

    public static bool IsCoupled(string? link) => link?.Contains(DecoupleSeparator) ?? false;

    public static string FirstDecoupledLink(string link) => link.SubstringBefore(DecoupleSeparator.ToString());


    /// <summary>
    /// String serializer that optionally supports arrays.
    /// <example><code>{ "Dev": "https://foo.com" } --> "https://foo.com"</code></example>
    /// <example><code>{ "Dev": ["https://foo.com", "https://bar.com"] } --> $"https://foo.com{<see cref="LinkCoupler.DecoupleSeparator"/>}https://bar.com"</code></example>
    /// </summary>
    public class CoupledStringConverter : Newtonsoft.Json.JsonConverter<string>
    {
        public override string? ReadJson(JsonReader reader, Type objectType, string? existingValue, bool hasExistingValue, Newtonsoft.Json.JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            if (reader.TokenType == JsonToken.StartArray)
            {
                string[] arrayValues = serializer.Deserialize<string[]>(reader)!;
                string coupled = LinkCoupler.Couple(arrayValues);
                return coupled;
            }

            return reader.Value as string;
        }

        public override void WriteJson(JsonWriter writer, string? value, Newtonsoft.Json.JsonSerializer serializer)
        {
            if (LinkCoupler.IsCoupled(value))
                serializer.Serialize(writer, LinkCoupler.Decouple(value!));
            else
                writer.WriteValue(value);
        }
    }
}
