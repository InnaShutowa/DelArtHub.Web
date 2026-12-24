using System.Text.Json.Serialization;

namespace DelArtHub.Core.Enums
{
    public enum GroupTypeEnum
    {
        [JsonStringEnumMemberName("regular_group")]
        RegularGroup,
        [JsonStringEnumMemberName("special_course")]
        SpecialCourse
    }
}
