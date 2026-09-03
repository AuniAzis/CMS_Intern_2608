namespace CMS_DataAccess.Dapper.DataDataAccess;

public interface ISqlDataAccess
{
    Task<IEnumerable<T>> LoadData<T, U>(string storedProcedure, U parameters, string connectionId = "DefaultConnection");
    Task<IEnumerable<T>> LoadDataSQL<T>(string sql, string connectionId = "DefaultConnection", int? commandTimeout = null);
    Task<IEnumerable<T>> LoadDataSQLPara<T, U>(string sql, U parameters, string connectionId = "DefaultConnection", int? commandTimeout = null);

    Task SaveData<T>(string storedProcedure, T parameters, string connectionId = "DefaultConnection");
    Task SaveDataSQL<T>(string sql, string connectionId = "DefaultConnection");
    Task SaveDataSQL<T>(string sql, T parameters, string connectionId = "DefaultConnection");
}