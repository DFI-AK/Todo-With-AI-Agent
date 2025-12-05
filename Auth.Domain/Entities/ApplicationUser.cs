using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;
using Todo.Libraries.Common;

namespace Auth.Domain.Entities
{
    public class ApplicationUser : IdentityUser<Guid>, IDomainEvent
    {
        public string? DisplayName { get; set; }

        public string? ProfilePhoto { get; set; }

        public ICollection<ApplicationUserRole> UserRoles { get; set; } = [];

        private readonly List<BaseEvent> _domainEvents = [];

        [NotMapped]
        public IReadOnlyCollection<BaseEvent> DomainEvents => _domainEvents.AsReadOnly();

        public void AddDomainEvent(BaseEvent domainEvent) => _domainEvents.Add(domainEvent);

        public void ClearDomainEvents() => _domainEvents.Clear();

        public void RemoveDomainEvent(BaseEvent domainEvent) => _domainEvents.Remove(domainEvent);
    }
}
