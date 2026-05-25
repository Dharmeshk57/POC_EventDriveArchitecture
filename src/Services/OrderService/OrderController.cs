using Contracts;
using Contracts.Events;
using MassTransit;
using Microsoft.AspNetCore.Mvc;
using OrderService.Models;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IPublishEndpoint _publishEndpoint;

    public OrderController(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    //[HttpPost]
    //public async Task<IActionResult> PlaceOrder()
    //{
    //    var order = new Contracts.Events.OrderPlaced
    //    {
    //        OrderId = Guid.NewGuid(),
    //        ProductName = "Laptop",
    //        Amount = 50000,
    //        CreatedAt = DateTime.UtcNow
    //    };

    //    await _publishEndpoint.Publish(order);

    //    return Ok("Order event published");
    //}
    [HttpPost]
    public async Task<IActionResult> PlaceOrder([FromBody] PlaceOrderRequest request)
    {
        var order = new OrderPlaced
        {
            OrderId = Guid.NewGuid(),
            ProductName = request.ProductName,
            Amount = request.Amount,
            CreatedAt = DateTime.UtcNow
        };

        await _publishEndpoint.Publish(order);

        return Ok(new
        {
            Message = "Order event published",
            OrderId = order.OrderId
        });
    }
}