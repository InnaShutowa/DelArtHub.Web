using System.Text.Json.Serialization;

namespace DelArtHub.Common.Enums
{
    public enum GroupTypeEnum
    {
        [JsonStringEnumMemberName("regular_group")]
        RegularGroup,
        [JsonStringEnumMemberName("special_course")]
        SpecialCourse
    }
}
