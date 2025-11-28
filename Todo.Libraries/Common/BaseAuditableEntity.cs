namespace Todo.Libraries.Common
{
    public class BaseAuditableEntity : BaseEntity<Guid>
    {
        public DateTimeOffset Created { get; set; }
        public DateTimeOffset LastModified { get; set; }
    }
}
