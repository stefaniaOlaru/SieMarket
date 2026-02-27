// See https://aka.ms/new-console-template for more information
using SieMarketApp.Model;
using SieMarketApp.Service;

class Program
{
    static void Main(string[] args)
    {
        Customer customer1 = new Customer { Id = 1, Name = "Stefania" };
        Customer customer2 = new Customer { Id = 2, Name = "Andrei" };

        Item laptop = new Item { Id = 101, Name = "Laptop", UnitPrice = 600 };
        Item mouse = new Item { Id = 102, Name = "Mouse", UnitPrice = 20 };
        Item keyboard = new Item { Id = 103, Name = "Keyboard", UnitPrice = 50 };

        Order order1 = new Order { Id = 1, Customer = customer1 };
        order1.Items.Add(new OrderItem { Product = laptop, Quantity = 1, PricePerItem = laptop.UnitPrice });
        order1.Items.Add(new OrderItem { Product = mouse, Quantity = 2, PricePerItem = mouse.UnitPrice });

        Order order2 = new Order { Id = 2, Customer = customer2 };
        order2.Items.Add(new OrderItem { Product = keyboard, Quantity = 3, PricePerItem = keyboard.UnitPrice });
        order2.Items.Add(new OrderItem { Product = mouse, Quantity = 1, PricePerItem = mouse.UnitPrice });

        Order order3 = new Order { Id = 3, Customer = customer1 };
        order3.Items.Add(new OrderItem { Product = keyboard, Quantity = 1, PricePerItem = keyboard.UnitPrice });

       OrderService orderService = new OrderService(new List<Order>{order1, order2, order3});
   

        decimal totalOrder1 = orderService.CalculateTotalPrice(order1);
        Console.WriteLine($"Total comanda {order1.Id} (cu discount dacă e cazul): {totalOrder1}");

        CustomerService customerService = new CustomerService(orderService);
        string topCustomer = customerService.FindTopCustomer();
        Console.WriteLine($"Clientul care a cheltuit cel mai mult: {topCustomer}");

        OrderItemService orderItemService = new OrderItemService(orderService);
        var popularProducts = orderItemService.GetPopularProduct();
        Console.WriteLine("\nProdusele populare și cantitatea totală vândută:");
        foreach (var kv in popularProducts)
        {
            Console.WriteLine($"{kv.Key} a fost vândut în cantitate totală: {kv.Value}");
        }
    }
}