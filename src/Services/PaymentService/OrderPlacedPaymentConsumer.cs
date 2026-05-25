using Contracts;
using MassTransit;

public class OrderPlacedPaymentConsumer : IConsumer<Contracts.Events.OrderPlaced>
{
    public Task Consume(ConsumeContext<Contracts.Events.OrderPlaced> context)
    {
        Console.WriteLine($"[Payment] Order {context.Message.OrderId}");
        return Task.CompletedTask;
    }
}