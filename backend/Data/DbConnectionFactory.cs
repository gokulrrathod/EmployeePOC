using Microsoft.Data.Sqlite;

namespace EmployeeApi.Data;

public interface IDbConnectionFactory
{
    SqliteConnection CreateConnection();
}

public class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default") ?? "Data Source=employees.db";
    }

    public SqliteConnection CreateConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }
}

public static class DbInitializer
{
    public static void Initialize(IDbConnectionFactory factory)
    {
        using var connection = factory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = SqlLoader.Load("CreateEmployeesTable.sql");
        cmd.ExecuteNonQuery();

        var countCmd = connection.CreateCommand();
        countCmd.CommandText = SqlLoader.Load("CountEmployees.sql");
        var count = (long)(countCmd.ExecuteScalar() ?? 0L);
        if (count == 0)
        {
            var seedCmd = connection.CreateCommand();
            seedCmd.CommandText = SqlLoader.Load("SeedEmployees.sql");
            seedCmd.ExecuteNonQuery();
        }
    }
}
