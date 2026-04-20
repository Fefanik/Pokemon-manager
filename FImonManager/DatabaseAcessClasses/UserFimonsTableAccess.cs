using Dapper;
using System.Data;
using System.Data.SQLite;

namespace FimonManager.DatabaseAccessClasses;

public class UserFimonsTableAccess
{
    public static void AddFimon(string user, long FimonId)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        cnn.Execute("INSERT INTO UserFimons (User, FimonId) VALUES (@user,@FimonId)", new { user, FimonId });
    }

    public static IEnumerable<int> GetFimonIdsForUser(string user)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        return cnn.Query<int>("SELECT FimonId FROM UserFimons WHERE User = @User", new { User = user });
    }
    public static void RemoveFimon(string user, long fimonId)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        cnn.Execute("DELETE FROM UserFimons WHERE FimonId = @FimonId AND User = @User", new { FimonId = fimonId, User = user });
    }
}
