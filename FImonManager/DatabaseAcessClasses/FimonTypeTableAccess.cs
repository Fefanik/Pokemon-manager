using Dapper;
using System.Data;
using System.Data.SQLite;

namespace FimonManager.DatabaseAccessClasses;
public class FimonTypeTableAccess
{
    public async static void AddFimonType(string type)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        await cnn.ExecuteAsync("INSERT INTO FimonTypes (Type) VALUES (@Type)", new { Type = type });
    }

    public static HashSet<string> GetFimonTypes()
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        return cnn.Query<string>("SELECT Type FROM FimonTypes").ToHashSet();
    }
}
