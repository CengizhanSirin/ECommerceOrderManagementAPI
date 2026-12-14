namespace ECommerceOrderManagement.AdminPanel.Services;

public static class QueryStringBuilder
{
    public static string Build(string path, IDictionary<string, object?> parameters)
    {
        var parts = parameters
            .Where(parameter => parameter.Value is not null && parameter.Value.ToString() != string.Empty)
            .Select(parameter => $"{parameter.Key}={Uri.EscapeDataString(FormatValue(parameter.Value!))}")
            .ToList();

        return parts.Count == 0 ? path : $"{path}?{string.Join("&", parts)}";
    }

    private static string FormatValue(object value) => value switch
    {
        Enum enumValue => Convert.ToInt32(enumValue).ToString(),
        bool boolValue => boolValue ? "true" : "false",
        _ => value.ToString() ?? string.Empty
    };
}