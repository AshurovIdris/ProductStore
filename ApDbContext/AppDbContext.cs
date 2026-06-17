using System.Data;
using Npgsql;

public class AppDbContext
{
    private string connString = "Host=localhost,Port=5432,Database=ProductStore;Username=postgres;Password=1234";
    public IDbConnection connection () =>new NpgsqlConnection(connString);
}