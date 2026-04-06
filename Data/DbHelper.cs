using Microsoft.Data.SqlClient;
using System.Data;

namespace BlazorERP.Data;

/// <summary>
/// Classic ADO.NET helper — raw Insert, Update, Delete, Select.
/// No Entity Framework. No external ORM.
/// </summary>
public class DbHelper
{
    private readonly string _connectionString;

    public DbHelper(string connectionString)
    {
        _connectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    /// <summary>Execute a non-query (INSERT / UPDATE / DELETE) and return rows affected.</summary>
    public async Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        await conn.OpenAsync();
        return await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>Execute a scalar query and return the first column of the first row.</summary>
    public async Task<object?> ExecuteScalarAsync(string sql, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        await conn.OpenAsync();
        return await cmd.ExecuteScalarAsync();
    }

    /// <summary>Execute a query and return a DataTable.</summary>
    public async Task<DataTable> ExecuteQueryAsync(string sql, params SqlParameter[] parameters)
    {
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        await conn.OpenAsync();
        var dt = new DataTable();
        using var reader = await cmd.ExecuteReaderAsync();
        dt.Load(reader);
        return dt;
    }

    /// <summary>Execute a query and map each row using a custom function.</summary>
    public async Task<List<T>> ExecuteReaderAsync<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] parameters)
    {
        var results = new List<T>();
        using var conn = CreateConnection();
        using var cmd = new SqlCommand(sql, conn);
        if (parameters.Length > 0) cmd.Parameters.AddRange(parameters);
        await conn.OpenAsync();
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            results.Add(map(reader));
        }
        return results;
    }

    /// <summary>Generic INSERT that returns the new IDENTITY value.</summary>
    public async Task<long> InsertAndGetIdAsync(string sql, params SqlParameter[] parameters)
    {
        var fullSql = sql + "; SELECT SCOPE_IDENTITY();";
        var result = await ExecuteScalarAsync(fullSql, parameters);
        return Convert.ToInt64(result);
    }
}
