using System.Text.Json.Serialization;

namespace DelArtHub.Core.Enums;

public enum WeekdaysEnum
{
    [JsonStringEnumMemberName("monday")]
    Monday = 1,

    [JsonStringEnumMemberName("tuesday")]
    Tuesday,

    [JsonStringEnumMemberName("wednesday")]
    Wednesday,

    [JsonStringEnumMemberName("thursday")]
    Thursday,

    [JsonStringEnumMemberName("friday")]
    Friday,

    [JsonStringEnumMemberName("saturday")]
    Saturday,

    [JsonStringEnumMemberName("sunday")]
    Sunday
}
