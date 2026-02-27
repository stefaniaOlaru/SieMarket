namespace SieMarketApp.Service;

public class CustomerService
{
    private OrderService orderService;

    public CustomerService(OrderService orderService)
    {
        this.orderService = orderService;
    }

    public string FindTopCustomer()
    {
        var orders = orderService.GetAllOrders();

        string topCustomer = null;
        decimal maxSpent = 0;

        var ordersByCustomer = orders.GroupBy(o => o.Customer);

        foreach(var group in ordersByCustomer)
        {
            decimal totalSpent = 0;

            foreach(var order in group)
            {
                totalSpent += orderService.CalculateTotalPrice(order);
            }

            if (totalSpent > maxSpent)
            {
                maxSpent = totalSpent;
                topCustomer = group.Key.Name; 
            }
        }

        return topCustomer;
    }
}
