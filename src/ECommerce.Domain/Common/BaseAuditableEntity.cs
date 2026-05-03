namespace ECommerce.Domain.Common;

public class BaseAuditableEntity : BaseEntity
{
    public DateTimeOffset Created { get; protected set; }
    public string? CreatedBy { get; protected set; }
    public DateTimeOffset? LastModified { get; protected set; }
    public string? ModifiedBy { get; protected set; }
}