using Dapper;
using System.Data;
using System.Data.SQLite;
using System.Security.Cryptography;
using System.Text;

namespace FimonManager.DatabaseAccessClasses;
public class UserLoginsTableAccess
{
    private static string HashPassword(string password)
    {
        byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
        byte[] hashBytes = SHA256.HashData(passwordBytes);

        StringBuilder builder = new();
        for (int i = 0; i < hashBytes.Length; i++)
        {
            builder.Append(hashBytes[i].ToString("x2"));
        }
        return builder.ToString();
    }

    public static bool CheckUsernameExistence(string username)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        string? existingUser = cnn.QueryFirstOrDefault<string>("SELECT Username FROM UserLogins WHERE Username = @username", new { username });
        return existingUser != null;
    }
    public async static void AddUser(string username, string password)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        string passwordHash = HashPassword(password);
        await cnn.ExecuteAsync("INSERT INTO UserLogins (Username, PasswordHash) VALUES (@username, @passwordHash)", new { username, passwordHash });
    }
    public static bool CheckUserExistence(string username, string password)
    {
        using IDbConnection cnn = new SQLiteConnection(DatabaseAccess.LoadConnectionString());
        string passwordHash = HashPassword(password);
        string? user = cnn.
            QueryFirstOrDefault<string>("SELECT Username FROM UserLogins WHERE Username = @username AND PasswordHash = @passwordHash",
            new { username, passwordHash });
        return user != null;
    }
}
