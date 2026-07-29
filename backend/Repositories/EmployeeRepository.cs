using EmployeeApi.Data;
using EmployeeApi.Models;
using Microsoft.Data.Sqlite;

namespace EmployeeApi.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public EmployeeRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<PagedResult<Employee>> GetPagedAsync(int page, int pageSize, string? search)
    {
        using var connection = _connectionFactory.CreateConnection();
        var searchParam = string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : $"%{search}%";

        var countCmd = connection.CreateCommand();
        countCmd.CommandText = SqlLoader.Load("CountEmployeesFiltered.sql");
        countCmd.Parameters.AddWithValue("@search", searchParam);
        var totalCount = Convert.ToInt32(await countCmd.ExecuteScalarAsync());

        var cmd = connection.CreateCommand();
        cmd.CommandText = SqlLoader.Load("GetEmployeesPaged.sql");
        cmd.Parameters.AddWithValue("@search", searchParam);
        cmd.Parameters.AddWithValue("@pageSize", pageSize);
        cmd.Parameters.AddWithValue("@offset", (page - 1) * pageSize);

        var items = new List<Employee>();
        using (var reader = await cmd.ExecuteReaderAsync())
        {
            while (await reader.ReadAsync())
                items.Add(Map(reader));
        }

        return new PagedResult<Employee>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Employee?> GetByIdAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = SqlLoader.Load("GetEmployeeById.sql");
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? Map(reader) : null;
    }

    public async Task<Employee> CreateAsync(Employee employee)
    {
        using var connection = _connectionFactory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = SqlLoader.Load("InsertEmployee.sql");
        cmd.Parameters.AddWithValue("@name", employee.Name);
        cmd.Parameters.AddWithValue("@email", employee.Email);
        cmd.Parameters.AddWithValue("@department", employee.Department);
        cmd.Parameters.AddWithValue("@salary", employee.Salary);

        var newId = Convert.ToInt32(await cmd.ExecuteScalarAsync());
        employee.Id = newId;
        return employee;
    }

    public async Task<bool> UpdateAsync(Employee employee)
    {
        using var connection = _connectionFactory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = SqlLoader.Load("UpdateEmployee.sql");
        cmd.Parameters.AddWithValue("@name", employee.Name);
        cmd.Parameters.AddWithValue("@email", employee.Email);
        cmd.Parameters.AddWithValue("@department", employee.Department);
        cmd.Parameters.AddWithValue("@salary", employee.Salary);
        cmd.Parameters.AddWithValue("@id", employee.Id);

        var rows = await cmd.ExecuteNonQueryAsync();
        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var connection = _connectionFactory.CreateConnection();
        var cmd = connection.CreateCommand();
        cmd.CommandText = SqlLoader.Load("DeleteEmployee.sql");
        cmd.Parameters.AddWithValue("@id", id);

        var rows = await cmd.ExecuteNonQueryAsync();
        return rows > 0;
    }

    private static Employee Map(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Email = reader.GetString(2),
        Department = reader.GetString(3),
        Salary = reader.GetDecimal(4)
    };
}
