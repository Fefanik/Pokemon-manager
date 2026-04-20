using System.Configuration;

namespace FimonManager.DatabaseAccessClasses;
public static class DatabaseAccess
{
    public static string LoadConnectionString(string id = "Default")
    {
        return ConfigurationManager.ConnectionStrings[id].ConnectionString;
    }
}
