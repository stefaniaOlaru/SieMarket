namespace SieMarketApp.Model;

public class OrderItem
{
    public Item Product { get; set; }
    public int Quantity { get; set; }
    public decimal PricePerItem { get; set; }

}
