using System.Data;
using MainApp.Data;
using Npgsql;

namespace MainApp;

public class CustomerService
{
    //3
    ApplictionDBContext context = new ApplictionDBContext();
    public DataSet GetCustomersRegisteredBetween(DateTime start, DateTime end)
    {
        using  var conn = context.Connect();
        conn.Open();
        var cmd = new NpgsqlCommand($"select * from customers where registration_date between @s and @e order by registration_date",conn);
        cmd.Parameters.AddWithValue("@s", start);
        cmd.Parameters.AddWithValue("@e",   end);
        var adapter = new NpgsqlDataAdapter(cmd);
        DataSet ds = new DataSet();
        adapter.Fill(ds);
        return ds;
    }
}

