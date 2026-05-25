namespace Contracts.Events;

public class OutOfStock
{
    public Guid OrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
}