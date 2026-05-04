using ECommerce.Domain.Events;
using MediatR;

namespace ECommerce.Domain.Products.Events;

public class LogProductCreated : INotificationHandler<ProductCreatedEvent>
{
    public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        Console.WriteLine("Start log product created event");
        return Task.CompletedTask;
    }
}