using Auth.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Todo.Libraries.Models;

namespace Auth.Infrastructure.Services
{
    internal sealed class TokenService(UserManager<ApplicationUser> userManager, IOptions<TokenModel> tokenModel) : ITokenService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly TokenModel _model = tokenModel.Value;

        public async ValueTask<AccessTokenResponse> CreateTokenAsync(string email, CancellationToken cancellation = default)
        {
            var user = await _userManager.FindByEmailAsync(email) ?? throw new InvalidOperationException("User not found.");
            var claims = await GetClaimsAsync(user);

            if (string.IsNullOrEmpty(_model.SecretKey)) throw new ApplicationException("Secret key is null");

            var key = GenerateSignature(_model.SecretKey);
            var tokenSecurity = new JwtSecurityToken(_model.Issuer,
                _model.Audience, claims,
                expires: DateTime.UtcNow.AddMinutes(_model.DurationInMinutes),
                signingCredentials: key,
                notBefore: DateTime.UtcNow);

            return new()
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(tokenSecurity),
                ExpiresIn = _model.DurationInMinutes * 60,
                RefreshToken = string.Empty
            };
        }

        async ValueTask<IEnumerable<Claim>> GetClaimsAsync(ApplicationUser user)
        {
            var claims = new List<Claim>();

            var userclaims = await _userManager.GetClaimsAsync(user);
            claims.AddRange(userclaims);

            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            claims.Add(new Claim("Authority", _model.Authority ?? string.Empty));
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));

            return claims;
        }

        SigningCredentials GenerateSignature(string secretKey)
        {
            var symmetricKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            return new(symmetricKey, SecurityAlgorithms.HmacSha256);
        }
    }
}
