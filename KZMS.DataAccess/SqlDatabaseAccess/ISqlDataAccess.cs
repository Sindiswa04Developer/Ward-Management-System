namespace KZMS.DataAccess.SqlDatabaseAccess
{
    public interface ISqlDataAccess
    {
        Task<IEnumerable<T>> GetData<T, P>(string spName, P parameter, string connection = "DefaultConnection");

        Task<int> SaveData<T>(string spName, T parameter, string connection = "DefaultConnection");
    }
}