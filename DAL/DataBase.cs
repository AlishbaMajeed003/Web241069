using Microsoft.Data.Sqlite;

namespace webPagedemo.DAL
{
    public static class DataBase
    {
       

       
       public static SqliteConnection GetConnection()

        {
            var conn = new SqliteConnection("Data source=Data/ToDo.db;");
            conn.Open();
            return conn;
        }
    }
}