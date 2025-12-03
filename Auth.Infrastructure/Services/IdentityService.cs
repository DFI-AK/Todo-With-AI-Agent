using Auth.Application.Common.Interfaces;
using Auth.Application.User.Command.CreateAccount;
using Auth.Domain.Constants;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Todo.Libraries.Models;

namespace Auth.Infrastructure.Services
{
    internal sealed class IdentityService(UserManager<ApplicationUser> userManager, IMapper mapper) : IIdentityService
    {
        private readonly UserManager<ApplicationUser> _userManager = userManager;
        private readonly IMapper _mapper = mapper;

        public async ValueTask<Result> CreateUserAsync(CreateAccountCommand command, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(command.Password)) throw new ApplicationException("Password is required.");

            var user = _mapper.Map<ApplicationUser>(command)
                ?? throw new ApplicationException("Failed to map the data to user entity.");

            var result = await _userManager.CreateAsync(user, command.Password);

            await _userManager.AddToRoleAsync(user, $"{Roles.User}");

            return result.ToApplication();
        }

        public async ValueTask<Result> DeleteAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId) ?? throw new InvalidOperationException("User not found.");
            var result = await _userManager.DeleteAsync(user);
            return result.ToApplication();
        }

        public async ValueTask<UserDto?> GetUserAsync(string userId, CancellationToken cancellationToken = default)
        {
            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new InvalidOperationException("User not found.");

            return _mapper.Map<UserDto>(user);
        }
    }
}
