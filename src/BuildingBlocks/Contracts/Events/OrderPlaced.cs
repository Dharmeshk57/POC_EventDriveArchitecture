namespace Contracts.Events;
public class OrderPlaced
{
    public Guid OrderId { get; set; }
    public string ProductName { get; set; }
    public decimal Amount { get; set; }
    public DateTime CreatedAt { get; set; }
}