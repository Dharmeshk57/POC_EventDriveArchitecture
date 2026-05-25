using MassTransit;
using Contracts.Events;

public class OutOfStockConsumer : IConsumer<OutOfStock>
{
    public Task Consume(ConsumeContext<OutOfStock> context)
    {
        Console.WriteLine($"[Email] Out of stock notification for {context.Message.ProductName}");
        return Task.CompletedTask;
    }
}