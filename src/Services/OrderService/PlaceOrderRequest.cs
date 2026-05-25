namespace OrderService.Models;

public class PlaceOrderRequest
{
    public string ProductName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}