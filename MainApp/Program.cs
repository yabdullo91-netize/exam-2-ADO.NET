using System.Data;
using MainApp;


var productService  = new ProductService();
var customerService = new CustomerService();
var orderService    = new OrderService();


//1
// var data = productService.GetProductsByCategory("Category A");
// foreach (DataRow row in data.Tables[0].Rows)
// {
//     System.Console.WriteLine($"{row["name"]} - {row["price"]}");
// }


//4
// var data = orderService.GetOrderCountByCustomer();
// foreach (DataRow row in data.Tables[0].Rows)
// {
//     Console.WriteLine($"Customer {row["customer_id"]} : {row["total"]}");
// }

//5
// var data = orderService.GetCustomerWithMaxOrders();
// foreach (DataRow row in data.Tables[0].Rows)
// {
//     Console.WriteLine(row["customer_id"]);
// }

//6
// var data = orderService.GetOrdersAboveAverageTotalPrice();
// foreach (DataRow row in data.Tables[0].Rows)
// {
//     Console.WriteLine(row["total_price"]);
// }

//7
// var data = orderService.GetOrdersByCustomer(1);
// foreach (DataRow row in data.Tables[0].Rows)
// {
//     Console.WriteLine(row["id"]);
// }

//10
// var data = orderService.GetProductOrderStatistics();

// foreach (DataRow row in data.Tables[0].Rows)
// {
//     Console.WriteLine(row["product_id"] + " " + row["orders"]);
// }
