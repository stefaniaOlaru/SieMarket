using SieMarketApp.Model;

namespace SieMarketApp.Service;

public class OrderService
{
    private List<Order> orders = new List<Order>();

    public OrderService(List<Order> orders)
    {
        this.orders = orders;
    }

    public List<Order> GetAllOrders()
    {
        return orders;
    }

    public decimal CalculateTotalPrice(Order order)
    {
        decimal totalPrice = 0;

        foreach(var item in order.Items)
        {
            totalPrice += item.PricePerItem * item.Quantity;

        }

        if (totalPrice > 500)
        {
            totalPrice = totalPrice - 0.1m * totalPrice;
        }

            return totalPrice;
    }
}
