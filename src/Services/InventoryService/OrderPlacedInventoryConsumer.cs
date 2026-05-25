using Contracts.Events;
using MassTransit;
using System.Collections;

public class OrderPlacedInventoryConsumer : IConsumer<OrderPlaced>
{
    private readonly IPublishEndpoint _publishEndpoint;

    static Dictionary<string, int> stock = new()
    {
        { "Laptop", 5 },
        { "Mobile", 10 }
    };
    public OrderPlacedInventoryConsumer(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var order = context.Message;

        if (stock.ContainsKey(order.ProductName) && stock[order.ProductName] > 0)
        {
            stock[order.ProductName]--;

            Console.WriteLine($"[Inventory] Stock reduced for {order.ProductName}");

            await _publishEndpoint.Publish(new InventoryUpdated
            {
                OrderId = order.OrderId,
                ProductName = order.ProductName,
                RemainingStock = stock[order.ProductName]
            });
        }
        else
        {
            Console.WriteLine($"[Inventory] Out of stock for {order.ProductName}");

            await _publishEndpoint.Publish(new OutOfStock
            {
                OrderId = order.OrderId,
                ProductName = order.ProductName
            });
        }
    }
}