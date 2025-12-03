using System.ComponentModel;

namespace Todo.Libraries.Models
{
    public record AccessTokenResponse
    {
        [property: Description("JWT access token")]
        public string? AccessToken { get; set; }

        [property: Description("JWT refresh token")]
        public string? RefreshToken { get; set; }

        [property: Description("Token expiry in milliseconds")]
        public int ExpiresIn { get; set; }
    }
}
