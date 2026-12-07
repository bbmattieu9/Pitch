using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;

namespace DotnetAPI.Data;

public class DataContextDapper(IConfiguration config)
{
    private IDbConnection CreateConnection() =>
        new SqlConnection(config.GetConnectionString("DefaultConnection"));

    public IEnumerable<T> LoadData<T>(string sqlCmd, object? parameters = null)
    {
        using IDbConnection db = CreateConnection();
        return db.Query<T>(sqlCmd, parameters);
    }

    public T LoadDataSingle<T>(string sqlCmd, object? parameters = null)
    {
        using IDbConnection db = CreateConnection();
        return db.QuerySingleOrDefault<T>(sqlCmd, parameters);
    }

    public bool ExecuteQuery(string sql, object? parameters = null)
    {
        using IDbConnection db = CreateConnection();
        return db.Execute(sql, parameters) > 0;
    }

    public int ExecuteSqlWithRowCount(string sql, object? parameters = null)
    {
        using IDbConnection db = CreateConnection();
        return db.Execute(sql, parameters);
    }
}
