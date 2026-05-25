using MassTransit;
using Contracts.Events;

public class InventoryUpdatedConsumer : IConsumer<InventoryUpdated>
{
    public Task Consume(ConsumeContext<InventoryUpdated> context)
    {
        Console.WriteLine($"[Email] Stock confirmed for Order {context.Message.OrderId}");
        return Task.CompletedTask;
    }
}