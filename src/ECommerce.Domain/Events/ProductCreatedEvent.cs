using ECommerce.Domain.Common;

namespace ECommerce.Domain.Events;

public class ProductCreatedEvent : BaseEvent
{
    public Guid ProductId { get; }
    public ProductCreatedEvent(Guid productId)
    {
        ProductId = productId;
    }
}