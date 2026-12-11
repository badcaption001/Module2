using System;
using System.Collections.Generic;
using System.Linq;

public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

class Program
{
    static void Main()
    {
        List<Order> orders = new List<Order>
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
        };

        var highValueOrders = orders.Where(o => o.TotalAmount > 500);

        var deliveredOrders = orders.Where(o => o.IsDelivered);

        var categoryWiseSales = orders
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalSales = g.Sum(o => o.TotalAmount)
            });

        var totalRevenue = orders.Sum(o => o.TotalAmount);

        var averageOrderValue = orders.Average(o => o.TotalAmount);

        var highestOrder = orders.OrderByDescending(o => o.TotalAmount).FirstOrDefault();

        var undeliveredOrders = orders.Where(o => !o.IsDelivered);

        var customerNames = orders.Select(o => o.CustomerName);

        var orderCount = orders.Count();

        Console.WriteLine("High Value Orders:");
        highValueOrders.ToList().ForEach(o => Console.WriteLine($"{o.CustomerName} - {o.TotalAmount}"));

        Console.WriteLine("\nDelivered Orders:");
        deliveredOrders.ToList().ForEach(o => Console.WriteLine(o.CustomerName));

        Console.WriteLine("\nCategory Wise Sales:");
        categoryWiseSales.ToList().ForEach(c => Console.WriteLine($"{c.Category} - {c.TotalSales}"));

        Console.WriteLine($"\nTotal Revenue: {totalRevenue}");
        Console.WriteLine($"Average Order Value: {averageOrderValue}");
        Console.WriteLine($"Highest Order: {highestOrder?.CustomerName} - {highestOrder?.TotalAmount}");

        Console.WriteLine("\nUndelivered Orders:");
        undeliveredOrders.ToList().ForEach(o => Console.WriteLine(o.CustomerName));

        Console.WriteLine("\nCustomer Names:");
        customerNames.ToList().ForEach(name => Console.WriteLine(name));

        Console.WriteLine($"\nTotal Orders: {orderCount}");
    }
}