using System.Text.Json.Serialization;

namespace DelArtHub.Common.Models
{
    public class DropdownOption
    {
        [JsonPropertyName("value")]
        public long Value { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; } = string.Empty;
    }
}
