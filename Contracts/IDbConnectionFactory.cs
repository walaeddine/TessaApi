using System.Data;

namespace Contracts;

public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync();
}