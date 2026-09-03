using Dapper;
using System.Data;
using Microsoft.Extensions.Configuration;
using System.Data.SqlClient;

namespace CMS_DataAccess.Dapper.DataDataAccess;

public class SqlDataAccess : ISqlDataAccess
{
    private readonly IConfiguration _config;
    private const int DefaultCommandTimeout = 120; // 2 minutes default timeout

    public SqlDataAccess(IConfiguration config)
    {
        _config = config;
    }

    private string ResolveConnectionString(string connectionId)
    {
        // 1. Standard pattern: ConnectionStrings section
        var cs = _config.GetConnectionString(connectionId);
        // 2. Direct key (in Values or environment)
        if (string.IsNullOrWhiteSpace(cs)) cs = _config[connectionId];
        // 3. Common custom key
        if (string.IsNullOrWhiteSpace(cs)) cs = _config["SqlConnectionString"];
        // 4. Environment variable fallback
        if (string.IsNullOrWhiteSpace(cs)) cs = Environment.GetEnvironmentVariable(connectionId);
        if (string.IsNullOrWhiteSpace(cs)) cs = Environment.GetEnvironmentVariable("SqlConnectionString");

        if (string.IsNullOrWhiteSpace(cs))
        {
            throw new InvalidOperationException($"Connection string '{connectionId}' not configured (checked ConnectionStrings, direct key, SqlConnectionString).");
        }
        return cs;
    }

    public async Task<IEnumerable<T>> LoadData<T, U>(
        string storedProcedure,
        U parameters,
        string connectionId = "DefaultConnection")
    {
        using IDbConnection connection = new SqlConnection(ResolveConnectionString(connectionId));

        return await connection.QueryAsync<T>(storedProcedure, parameters,
            commandType: CommandType.StoredProcedure,
            commandTimeout: DefaultCommandTimeout);
    }

    public async Task<IEnumerable<T>> LoadDataSQL<T>(
        string sql,
        string connectionId = "DefaultConnection",
        int? commandTimeout = null)
    {
        using IDbConnection connection = new SqlConnection(ResolveConnectionString(connectionId));

        return await connection.QueryAsync<T>(sql,
            commandType: CommandType.Text,
            commandTimeout: commandTimeout ?? DefaultCommandTimeout);
    }

    public async Task<IEnumerable<T>> LoadDataSQLPara<T, U>(
        string sql,
        U parameters,
        string connectionId = "DefaultConnection",
        int? commandTimeout = null)
    {
        using IDbConnection connection = new SqlConnection(ResolveConnectionString(connectionId));

        return await connection.QueryAsync<T>(sql, parameters,
            commandType: CommandType.Text,
            commandTimeout: commandTimeout ?? DefaultCommandTimeout);
    }

    public async Task SaveData<T>(
        string storedProcedure,
        T parameters,
        string connectionId = "DefaultConnection")
    {
        using IDbConnection connection = new SqlConnection(ResolveConnectionString(connectionId));

        await connection.ExecuteAsync(storedProcedure, parameters,
            commandType: CommandType.StoredProcedure,
            commandTimeout: DefaultCommandTimeout);
    }

    public async Task SaveDataSQL<T>(
        string sql,
        string connectionId = "DefaultConnection")
    {
        using IDbConnection connection = new SqlConnection(ResolveConnectionString(connectionId));

        await connection.ExecuteAsync(sql,
            commandType: CommandType.Text,
            commandTimeout: DefaultCommandTimeout);
    }

    public async Task SaveDataSQL<T>(
        string sql,
        T parameters,
        string connectionId = "DefaultConnection")
    {
        using IDbConnection connection = new SqlConnection(ResolveConnectionString(connectionId));

        await connection.ExecuteAsync(sql, parameters,
            commandType: CommandType.Text,
            commandTimeout: DefaultCommandTimeout);
    }

}
