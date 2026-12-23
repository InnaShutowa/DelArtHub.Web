using System.Text.Json.Serialization;

namespace DelArtHub.Core.Enums
{
    public enum LevelTrainingEnum
    {
        [JsonStringEnumMemberName("beginner")]
        Beginner = 1,

        [JsonStringEnumMemberName("pro")]
        Pro
    }
}
