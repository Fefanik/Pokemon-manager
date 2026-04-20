using System.Text;
using System.Text.Json;

namespace FimonManager;
public static class JsonExport
{
    public static JsonSerializerOptions GetOptions()
    {
        return new()
        {
            WriteIndented = true
        };
    }

    public static async Task<bool> ExportFimondexToJson(List<Fimon> fimons, string username, JsonSerializerOptions options)
    {
        string filePath = username + ".json";
        string jsonData = JsonSerializer.Serialize(fimons, options);
        try
        {
            await Task.Run(() =>
            {
                using StreamWriter sw = new(filePath, false, Encoding.UTF8);
                sw.Write(jsonData);
            });
        }
        catch
        {
            return false;
        }
        return true;
    }
}
