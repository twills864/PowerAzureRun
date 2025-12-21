using AzureSpreadsheetParser.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System.Text;

namespace AzureSpreadsheetParser.DevTest;

internal static class DbStringUtil
{
    public static string ToLowercaseDashed(string input)
    {
        var sb = new StringBuilder(input.Length * 2);

        sb.Append(char.ToLowerInvariant(input[0]));
        for (int i = 1; i < input.Length; i++)
        {
            char c = input[i];
            if (!char.IsUpper(c))
                sb.Append(c);
            else
            {
                sb.Append('-');
                sb.Append(char.ToLowerInvariant(c));
            }
        }

        return sb.ToString();
    }


    public static string SetClipboard(object serializeMeCapn, Formatting formatting = Formatting.Indented)
    {
        var settings = new JsonSerializerSettings
        {
            ContractResolver = new IgnoreRootParentContractResolver(),
            Converters = { new PortalStringJsonConverter() }
        };
        var serialized = JsonConvert.SerializeObject(serializeMeCapn, formatting, settings);
        SetClipboard(serialized);
        return serialized;
    }
    public static void SetClipboard(string serialized)
    {
        var staThread = new Thread(() =>
        {
            try
            {
                Clipboard.SetText(serialized);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debugger.Break();
                throw;
            }
        });

        staThread.SetApartmentState(ApartmentState.STA);
        staThread.IsBackground = true;
        staThread.Start();
        staThread.Join();
    }

    private sealed class PortalStringJsonConverter : JsonConverter<PortalString>
    {
        public override void WriteJson(JsonWriter writer, PortalString? value, JsonSerializer serializer)
            => writer.WriteValue(value?.Url);

        public override PortalString ReadJson(
            JsonReader reader,
            Type objectType,
            PortalString? existingValue,
            bool hasExistingValue,
            JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            if (reader.TokenType != JsonToken.String)
                throw new JsonSerializationException($"Expected string, got {reader.TokenType}");

            return new PortalString((string)reader.Value);
        }
    }

    private sealed class IgnoreRootParentContractResolver : DefaultContractResolver
    {
        private static readonly HashSet<string> Ignored =
            new(StringComparer.Ordinal) { "_Root", "_Parent" };

        protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
        {
            var props = base.CreateProperties(type, memberSerialization);

            // Remove any property whose *JSON name* matches (respects [JsonProperty("...")])
            for (int i = props.Count - 1; i >= 0; i--)
            {
                if (Ignored.Contains(props[i].PropertyName))
                    props.RemoveAt(i);
            }

            return props;
        }
    }
}
