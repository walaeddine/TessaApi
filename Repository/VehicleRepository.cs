using Contracts;
using Dapper;
using Entities.Models;

namespace Repository;

public sealed class VehicleRepository : IVehicleRepository
{
    private readonly IDbConnectionFactory _dbConnectionFactory;
    private const string VehiclesTable = "VEHICLES";
    public VehicleRepository(IDbConnectionFactory dbConnectionFactory)
    {
        _dbConnectionFactory = dbConnectionFactory;
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync()
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        var sql = $"SELECT * FROM {VehiclesTable};";
        return await connection.QueryAsync<Vehicle>(sql);
    }

    public async Task<Vehicle?> GetByIdAsync(string id)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        var sql = $"SELECT * FROM {VehiclesTable} WHERE id = ?;";
        var parameters = new DynamicParameters();
        parameters.Add("1", id);

        return await connection.QuerySingleOrDefaultAsync<Vehicle>(sql, parameters);
    }

    public async Task<bool> CreateAsync(Vehicle vehicle)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        var sql = $"INSERT INTO {VehiclesTable} (id, chassisNo, model, type, application, cab, year) VALUES (?, ?, ?, ?, ?, ?, ?);";
        var parameters = new DynamicParameters();
        parameters.Add("1", vehicle.Id);
        parameters.Add("2", vehicle.ChassisNo);
        parameters.Add("3", vehicle.Model);
        parameters.Add("4", vehicle.Type);
        parameters.Add("5", vehicle.Application);
        parameters.Add("6", vehicle.Cab);
        parameters.Add("7", vehicle.Year);
        var result = await connection.ExecuteAsync(sql, parameters);

        return result > 0;
    }

    public async Task<bool> UpdateAsync(Vehicle vehicle)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        var sql = $"UPDATE {VehiclesTable} SET chassisNo = ?, model = ?, type = ?, application = ?, cab = ?, year = ? WHERE id = ?;";
        var parameters = new DynamicParameters();
        parameters.Add("1", vehicle.ChassisNo);
        parameters.Add("2", vehicle.Model);
        parameters.Add("3", vehicle.Type);
        parameters.Add("4", vehicle.Application);
        parameters.Add("5", vehicle.Cab);
        parameters.Add("6", vehicle.Year);
        parameters.Add("7", vehicle.Id);

        var result = await connection.ExecuteAsync(sql, parameters);
        return result > 0;
    }

    public async Task<bool> DeleteByIdAsync(string id)
    {
        using var connection = await _dbConnectionFactory.CreateConnectionAsync();

        var sql = $"DELETE FROM {VehiclesTable} WHERE id = ?;";
        var parameters = new DynamicParameters();
        parameters.Add("1", id);
        var affectedRows = await connection.ExecuteAsync(sql, parameters);
        return affectedRows > 0;
    }
}