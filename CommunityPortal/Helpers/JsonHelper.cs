using System.Text.Json;

public static class JsonHelper
{
    public static Dictionary<string, object?> ParseParams(JsonElement body, string propertyName)
    {
        var dict = new Dictionary<string, object?>();
        if (body.TryGetProperty(propertyName, out var propJson))
        {
            foreach (var prop in propJson.EnumerateObject())
            {
                dict.Add(prop.Name, prop.Value.ValueKind switch
                {
                    JsonValueKind.String => prop.Value.GetString()!,
                    JsonValueKind.Number => prop.Value.GetDecimal(),
                    JsonValueKind.True => true,
                    JsonValueKind.False => false,
                    _ => null
                });
            }
        }
        return dict;
    }

    public static Dictionary<string, string> ParseSortParams(JsonElement body, string propertyName)
    {
        var dict = new Dictionary<string, string>();
        if (body.TryGetProperty(propertyName, out var propJson))
        {
            foreach (var prop in propJson.EnumerateObject())
            {
                dict.Add(prop.Name, prop.Value.GetString() ?? "ASC");
            }
        }
        return dict;
    }
}
