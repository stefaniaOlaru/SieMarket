namespace SieMarketApp.Service;

public class OrderItemService
{
    private OrderService orderService;

    public OrderItemService(OrderService orderService)
    {
        this.orderService = orderService;
    }

    public Dictionary<string, int> GetPopularProduct()
    {
        var orders = orderService.GetAllOrders();
        var popularProduct = new Dictionary<string, int>();

        foreach (var order in orders)
        {
            foreach(var item in order.Items)
            {
                if (popularProduct.ContainsKey(item.Product.Name))
                {
                    popularProduct[item.Product.Name] += item.Quantity;
                }
                else
                {
                    popularProduct[item.Product.Name] = item.Quantity;
                }
            }
        }

        return popularProduct;
    }
}
