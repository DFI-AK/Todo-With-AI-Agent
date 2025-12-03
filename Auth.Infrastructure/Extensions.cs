using Microsoft.AspNetCore.Identity;
using Todo.Libraries.Models;

namespace Auth.Infrastructure
{
    public static class Extensions
    {
        public static Result ToApplication(this IdentityResult result)
            => result.Succeeded
            ? Result.Success()
            : Result.Failure(result.Errors.Select(x => x.Description));
    }
}
