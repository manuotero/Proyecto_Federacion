using System.Text.Json;
using core.data;

public sealed record ResponseEnvelope(
    ResponseStatus Status,
    JsonElement? Data = null,
    string? RequestId = null
)
{
    public static ResponseEnvelope Create(
        ResponseStatus status,
        object? payload = null,
        JsonSerializerOptions? options = null) =>
        new(
            status,
            payload is null ? null : JsonSerializer.SerializeToElement(payload, options),
            Guid.NewGuid().ToString("N")[..8] // Útil para correlacionar peticiones en los logs
        );

    public bool IsOk => (int)Status is < 300;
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