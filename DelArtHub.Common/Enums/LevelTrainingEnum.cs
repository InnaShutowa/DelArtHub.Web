using System.Text.Json.Serialization;

namespace DelArtHub.Common.Enums
{
    public enum LevelTrainingEnum
    {
        [JsonStringEnumMemberName("beginner")]
        Beginner = 1,

        [JsonStringEnumMemberName("pro")]
        Pro
    }
}
