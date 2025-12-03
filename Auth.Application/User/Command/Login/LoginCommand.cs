using Auth.Application.Common.Interfaces;
using Auth.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Todo.Libraries.Models;

namespace Auth.Application.User.Command.Login
{
    public record LoginCommand(string Email, string Password) : IRequest<AccessTokenResponse>;

    internal sealed class LoginCommandHandler(UserManager<ApplicationUser> userManager, ITokenService service) : IRequestHandler<LoginCommand, AccessTokenResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly ITokenService _tokenService = service;

        public async Task<AccessTokenResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email)
                ?? throw new InvalidOperationException("User with this mail not found.");

            var pwdCheck = await _userManager.CheckPasswordAsync(user, request.Password);

            if (!pwdCheck)
            {
                throw new UnauthorizedAccessException("Password is incorrect.");
            }

            return await _tokenService.CreateTokenAsync(request.Email, cancellationToken);
        }
    }
}
