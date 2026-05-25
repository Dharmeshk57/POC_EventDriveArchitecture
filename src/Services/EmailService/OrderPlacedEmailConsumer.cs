using Contracts;
using MassTransit;
using Contracts.Events;

public class OrderPlacedEmailConsumer : IConsumer<OrderPlaced>
{
    public Task Consume(ConsumeContext<OrderPlaced> context)
    {
        Console.WriteLine($"[Email] Order {context.Message.OrderId}");
        return Task.CompletedTask;
    }
}