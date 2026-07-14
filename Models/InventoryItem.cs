namespace ProductInventorySystem.Models;

public class InventoryItem
{
    public int Id { get; set; }
    public required string SKU { get; set; }

    public int Quantity
    {
        get => field;
        set
        {
            if (value < 0) throw new ArgumentException("Inventory stock levels cannot be negative.");
            field = value;
        }
    }
}