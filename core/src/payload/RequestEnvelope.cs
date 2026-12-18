using System.Text.Json;

public sealed record RequestEnvelope(
    RequestMethod Command,
    JsonElement? Data = null,
    string? RequestId = null
)
{
    public static RequestEnvelope Create(
        RequestMethod command,
        object? payload = null,
        JsonSerializerOptions? options = null) =>
        new(
            command,
            payload is null ? null : JsonSerializer.SerializeToElement(payload, options),
            Guid.NewGuid().ToString("N")[..8] // Útil para correlacionar peticiones en los logs
        );

    public T? DeserializeData<T>(JsonSerializerOptions? options = null)
    {
        if (Data is not { } element ||
            element.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
        {
            return default;
        }

        return element.Deserialize<T>(options);
    }
}