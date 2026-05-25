namespace Contracts.Events;

public class InventoryUpdated
{
    public Guid OrderId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int RemainingStock { get; set; }
}