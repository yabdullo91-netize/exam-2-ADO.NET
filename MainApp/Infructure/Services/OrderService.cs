using System.Data;
using MainApp.Data;
using Npgsql;

namespace MainApp;

public class OrderService
{
    ApplictionDBContext context = new ApplictionDBContext(); 
    //4
    
    public DataSet GetOrderCountByCustomer()
    {
        using var conn = context.Connect();
        conn.Open();
        using var adapter = new NpgsqlDataAdapter("select customer_id, count(*) as total from orders group by customer_id", conn);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
  //5
    public DataSet GetCustomerWithMaxOrders()
    {
        using var conn = context.Connect();
        conn.Open();
        var adapter = new NpgsqlDataAdapter("select customer_id, count(*) as total from orders group by customer_id order by total desc limit 1", conn);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

  //6
    public DataSet GetOrdersAboveAverageTotalPrice()
    {
        using var conn = context.Connect();
        conn.Open();
        using var adapter = new NpgsqlDataAdapter("select * from orders where total_price > (select avg(total_price) from orders)", conn);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

 //7
    public DataSet GetOrdersByCustomer(int customerId)
    {
        using var conn = context.Connect();
        conn.Open();
        using var cmd = new NpgsqlCommand("select * from orders where customer_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", customerId);
        using var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
//8
    public DataSet GetNewOrdersSortedByDate()
    {
        using var conn = context.Connect();
        conn.Open();
        using var adapter = new NpgsqlDataAdapter("select * from orders where status='новый' order by order_date", conn);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }

   //10
    public DataSet GetProductOrderStatistics()
    {
        using var conn = context.Connect();
        conn.Open();
        var adapter = new NpgsqlDataAdapter("select product_id, count(*) as orders, sum(total_price) as money from orders group by product_id",conn);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
}
