using Dapper;
using System.Data;
using System.Data.SQLite;

namespace FimonManager.DatabaseAccessClasses;
public class AllFimonTableAccess
{
    public static int AddFimon(string name, string type, int attack, int hp, int speed, int level, string description)
    {
        int lastId;
        using (SQLiteConnection cnn = new(DatabaseAccess.LoadConnectionString()))
        {
            cnn.Open();
            string query = "INSERT INTO AllFimons (Name, Type, Attack, Hp, Speed ,Level, Description) VALUES (@Name, @Type, @Attack, @Hp, @Speed , @Level, @Description)";
            cnn.Execute(query, new { Name = name, Type = type, Attack = attack, Hp = hp, Speed = speed, Level = level, Description = description });
            lastId = cnn.QuerySingle<int>("select last_insert_rowid() as Id");
        }
        return lastId;
    }

    public static IEnumerable<Fimon> GetFimonsByIds(IEnumerable<int> ids)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        return cnn.Query<Fimon>("SELECT Id, Name, Type, Attack, Hp, Speed, Level, Description FROM AllFimons WHERE Id IN @ids", new { ids = ids.ToList() });
    }

    public static void RemoveFimon(long fimonId)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        cnn.Execute("DELETE FROM AllFimons WHERE ID = @Id", new { Id = fimonId });
    }

    public static void ModifyFimon(Fimon fimon)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        cnn.Execute("UPDATE AllFimons SET Name = @Name, Type = @Type, Attack = @Attack, Hp = @Hp, Speed = @Speed, Level = @Level, Description = @Description WHERE Id = @Id", fimon);
    }

}
