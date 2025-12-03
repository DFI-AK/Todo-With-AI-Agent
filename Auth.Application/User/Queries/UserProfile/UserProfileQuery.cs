using Auth.Application.Common.Interfaces;
using Todo.Libraries.Common;
using Todo.Libraries.Models;

namespace Auth.Application.User.Queries.UserProfile
{
    public record UserProfileQuery : IRequest<UserDto>;

    internal sealed class UserProfileQueryHandler(IIdentityService identity, IUser currentUser) : IRequestHandler<UserProfileQuery, UserDto>
    {
        private readonly IIdentityService _identity = identity;
        private readonly IUser _currentUser = currentUser;
        public async Task<UserDto> Handle(UserProfileQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(_currentUser.Id))
            {
                throw new UnauthorizedAccessException();
            }
            return await _identity.GetUserAsync(_currentUser.Id, cancellationToken) ?? throw new UnauthorizedAccessException();
        }
    }
}
