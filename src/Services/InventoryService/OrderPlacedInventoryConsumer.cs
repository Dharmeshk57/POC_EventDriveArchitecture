using Contracts.Events;
using MassTransit;

public class OrderPlacedInventoryConsumer : IConsumer<OrderPlaced>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrderPlacedInventoryConsumer> _logger;

    static Dictionary<string, int> stock = new()
    {
        { "Laptop", 5 },
        { "Mobile", 10 }
    };

    public OrderPlacedInventoryConsumer(IPublishEndpoint publishEndpoint, ILogger<OrderPlacedInventoryConsumer> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderPlaced> context)
    {
        var order = context.Message;

        _logger.LogInformation("[Inventory] Processing order {OrderId} for {ProductName}", order.OrderId, order.ProductName);

        // Demo hook for the retry/dead-letter flow: send "FailTest" as the product name
        // to make this consumer always throw, so it retries and then lands in inventory-queue_error.
        if (string.Equals(order.ProductName, "FailTest", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogWarning("[Inventory] Simulated failure while processing order {OrderId}", order.OrderId);
            throw new InvalidOperationException($"Simulated processing failure for order {order.OrderId}");
        }

        if (stock.ContainsKey(order.ProductName) && stock[order.ProductName] > 0)
        {
            stock[order.ProductName]--;

            _logger.LogInformation("[Inventory] Stock reduced for {ProductName}, remaining {RemainingStock}", order.ProductName, stock[order.ProductName]);

            await _publishEndpoint.Publish(new InventoryUpdated
            {
                OrderId = order.OrderId,
                ProductName = order.ProductName,
                RemainingStock = stock[order.ProductName]
            });
        }
        else
        {
            _logger.LogWarning("[Inventory] Out of stock for {ProductName}", order.ProductName);

            await _publishEndpoint.Publish(new OutOfStock
            {
                OrderId = order.OrderId,
                ProductName = order.ProductName
            });
        }
    }
}
