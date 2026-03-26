using System.Data;
using MainApp.Data;
using Npgsql;

namespace MainApp;

public class ProductService
{
    //1
    ApplictionDBContext context = new ApplictionDBContext();
    public DataSet GetProductsByCategory(string category)
    {
        using  var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand($"select * from products where category = @c", conn);
        cmd.Parameters.AddWithValue("@c", category);
        var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
    //2
    public DataSet GetUniqueManufacturers()
    {
        using var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand("select distinct manufacturer fom products", conn);
        var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
}
