using System.Security.Claims;
using Todo.Libraries.Common;

namespace Todo.API.Infrastructure
{
    public class CurrentUser(IHttpContextAccessor httpContextAccessor) : IUser
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;

        public string? Id => _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public string[] Roles => _httpContextAccessor.HttpContext?.User?.FindAll(ClaimTypes.Role).Select(x => x.Value).ToArray() ?? [];
    }
}
