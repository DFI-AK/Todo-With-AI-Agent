using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Todo.Libraries.Models
{
    public record UserDto
    {
        [Required]
        [property: Description("Display name of the user")]
        public string? DisplayName { get; init; }

        [property: Description("Profile photo of the user")]
        public string? ProfilePhoto { get; init; }

        [Required]
        [property: Description("Email address of user")]
        public string? Email { get; init; }

        [property: Description("Phone number of user")]
        public string? PhoneNumber { get; init; }
    }
}
