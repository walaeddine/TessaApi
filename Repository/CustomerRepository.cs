using Contracts;
using Dapper;
using Entities.Models;
using Shared.RequestFeatures;

namespace Repository;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;
    private const string dataTable = "CUSTOMER";
    public CustomerRepository(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync(CustomerParameters customerParameters)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();
        var customers = new List<Customer>();

        // Whitelist allowed columns for ordering
        var validOrderByColumns = new[] { "Name", "FleetSize", "Country" };
        var orderBy = validOrderByColumns.Contains(customerParameters.OrderBy, StringComparer.OrdinalIgnoreCase)
            ? customerParameters.OrderBy
            : "Name";

        // Build WHERE clause
        var whereClauses = new List<string>
        {
            $"FleetSize BETWEEN {customerParameters.MinFleetSize} AND {customerParameters.MaxFleetSize}"
        };

        if (!string.IsNullOrWhiteSpace(customerParameters.SearchTerm))
        {
            var escapedSearchTerm = customerParameters.SearchTerm.Replace("'", "''");
            whereClauses.Add($"Name ILIKE '%{escapedSearchTerm}%'");
        }

        var sql = $@"
        SELECT * FROM {dataTable}
        WHERE {string.Join(" AND ", whereClauses)}
        ORDER BY {orderBy};
    ";

        return await connection.QueryAsync<Customer>(sql); // No parameters used — all inlined
    }





    public async Task<Customer?> GetByIdAsync(string id)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        var sql = $"SELECT * FROM {dataTable} WHERE id = ?;";
        var parameters = new DynamicParameters();
        parameters.Add("1", id);

        return await connection.QuerySingleOrDefaultAsync<Customer>(sql, parameters);
    }
}