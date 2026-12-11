
using Module2_LINQ;

List<Order> orders = new List<Order>
{
    new Order
    {
        OrderId = 101,
        CustomerName = "Anbu",
        Category = "Electronics",
        TotalAmount = 1200.00m,
        IsDelivered = true
    },

    new Order
    {
        OrderId = 102,
        CustomerName = "Babu",
        Category = "Books",
        TotalAmount = 45.50m,
        IsDelivered = true
    },

    new Order
    {
        OrderId = 103,
        CustomerName = "Chitra",
        Category = "Clothing",
        TotalAmount = 150.00m,
        IsDelivered = false
    },

    new Order
    {
        OrderId = 104,
        CustomerName = "Riyaz",
        Category = "Electronics",
        TotalAmount = 350.00m,
        IsDelivered = true
    },

    new Order
    {
        OrderId = 105,
        CustomerName = "David",
        Category = "Electronics",
        TotalAmount = 800.00m,
        IsDelivered = false
    },

    new Order
    {
        OrderId = 106,
        CustomerName = "Bavani",
        Category = "Clothing",
        TotalAmount = 90.00m,
        IsDelivered = true
    }
};

Console.WriteLine("\n--- Delivered Orders ---");

var deliveredOrders = orders
    .Where(order => order.IsDelivered == true)
    .ToList();

deliveredOrders.ForEach(order =>
{
    Console.WriteLine(
        $"Order ID: {order.OrderId}, " +
        $"Customer: {order.CustomerName}, " +
        $"Amount: {order.TotalAmount}");
});


Console.WriteLine("\n--- Electronics Orders ---");

var electronicsOrders = orders
    .Where(order => order.Category == "Electronics")
    .ToList();

electronicsOrders.ForEach(order =>
{
    Console.WriteLine(
        $"Order ID: {order.OrderId}, " +
        $"Customer: {order.CustomerName}, " +
        $"Amount: {order.TotalAmount}");
});

Console.WriteLine("\n--- Orders Sorted by Amount (Ascending) ---");

var sortedOrders = orders
    .OrderBy(order => order.TotalAmount)
    .ToList();

sortedOrders.ForEach(order =>
{
    Console.WriteLine(
        $"Customer: {order.CustomerName}, " +
        $"Amount: {order.TotalAmount}");
});

Console.WriteLine("\n--- Total Sales Amount ---");

decimal totalSales = orders.Sum(order => order.TotalAmount);

Console.WriteLine($"Total Sales: {totalSales}");


Console.WriteLine("\n--- Average Order Value ---");

decimal averageOrderValue = orders.Average(order => order.TotalAmount);

Console.WriteLine($"Average Order Value: {averageOrderValue}");

Console.WriteLine("\n--- Orders Grouped by Category ---");

var groupedOrders = orders.GroupBy(order => order.Category);

foreach (var group in groupedOrders)
{
    Console.WriteLine($"\nCategory: {group.Key}");

    foreach (var order in group)
    {
        Console.WriteLine(
            $"Customer: {order.CustomerName}, " +
            $"Amount: {order.TotalAmount}");
    }
}


Console.WriteLine("\n--- Order Count ---");

int totalOrders = orders.Count();

int deliveredCount = orders.Count(order => order.IsDelivered);

int pendingCount = orders.Count(order => !order.IsDelivered);

Console.WriteLine($"Total Orders: {totalOrders}");
Console.WriteLine($"Delivered Orders: {deliveredCount}");
Console.WriteLine($"Pending Orders: {pendingCount}");
//count

Console.WriteLine("\n--- Highest and Lowest Order Amount ---");

decimal highestOrder = orders.Max(order => order.TotalAmount);

decimal lowestOrder = orders.Min(order => order.TotalAmount);

Console.WriteLine($"Highest Order Amount: {highestOrder}");
Console.WriteLine($"Lowest Order Amount: {lowestOrder}");

//minmax

Console.WriteLine("\n--- Customer Name and Order Amount ---");

var customerDetails = orders.Select(order => new
{
    order.CustomerName,
    order.TotalAmount
});

foreach (var customer in customerDetails)
{
    Console.WriteLine(
        $"Customer: {customer.CustomerName}, " +
        $"Amount: {customer.TotalAmount}");
}

//all(or)any

Console.WriteLine("\n--- Any and All Conditions ---");

bool hasHighValueOrder = orders.Any(order => order.TotalAmount > 1000);

bool allOrdersDelivered = orders.All(order => order.IsDelivered);

Console.WriteLine($"Any order above 1000: {hasHighValueOrder}");
Console.WriteLine($"Are all orders delivered: {allOrdersDelivered}");

//FirstOrDefault()

Console.WriteLine("\n--- Find Order by Order ID ---");

var searchOrder = orders.FirstOrDefault(order => order.OrderId == 104);

if (searchOrder != null)
{
    Console.WriteLine($"Order ID: {searchOrder.OrderId}");
    Console.WriteLine($"Customer: {searchOrder.CustomerName}");
    Console.WriteLine($"Category: {searchOrder.Category}");
    Console.WriteLine($"Amount: {searchOrder.TotalAmount}");
}
else
{
    Console.WriteLine("Order not found.");
}
//unique

Console.WriteLine("\n--- Unique Product Categories ---");

var uniqueCategories = orders
    .Select(order => order.Category)
    .Distinct()
    .ToList();

uniqueCategories.ForEach(category =>
{
    Console.WriteLine(category);
});
//Distinct

Console.WriteLine("\n--- Convert LINQ Results ---");

List<Order> electronicsList = orders
    .Where(order => order.Category == "Electronics")
    .ToList();

Order[] deliveredArray = orders
    .Where(order => order.IsDelivered)
    .ToArray();

Console.WriteLine($"Electronics List Count: {electronicsList.Count}");
Console.WriteLine($"Delivered Array Length: {deliveredArray.Length}");


Console.WriteLine($"Total Orders: {orders.Count}");
Console.WriteLine($"Delivered Orders: {deliveredOrders.Count}");