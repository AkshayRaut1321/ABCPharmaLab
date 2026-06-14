using System.Text.Json;

namespace ABCPharmacy.Infrastructure.Persistence;

public class JsonFileStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public async Task<List<T>> ReadAsync<T>(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }

        var json = await File.ReadAllTextAsync(filePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<T>();
        }

        return JsonSerializer.Deserialize<List<T>>(json, JsonOptions) ?? new List<T>();
    }

    public async Task WriteAsync<T>(string filePath, List<T> data)
    {
        var json = JsonSerializer.Serialize(data, JsonOptions);

        await File.WriteAllTextAsync(filePath, json);
    }
}