using Microsoft.AspNetCore.Identity;

namespace Auth.Domain.Entities
{
    public class ApplicationRole : IdentityRole<Guid>
    {
        public ICollection<ApplicationUserRole> UserRoles { get; set; } = [];
        public ApplicationRole() { }
        public ApplicationRole(string roleName) : base(roleName) { }
    }
}
