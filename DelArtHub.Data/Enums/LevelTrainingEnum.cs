using System.Text.Json.Serialization;

namespace DelArtHub.Data.Enums
{
    public enum LevelTrainingEnum
    {
        [JsonStringEnumMemberName("beginner")]
        Beginner = 1,

        [JsonStringEnumMemberName("pro")]
        Pro
    }
}
