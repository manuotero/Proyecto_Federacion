

using System.Buffers.Binary;
using System.Text.Json;

namespace core.Protocol;

public static class ProtocolSerializer
{
    private const int HeaderSize = 4;

    // 16 MB por defecto (cubre archivos .edorteam de hasta ~11-12 MB en Base64)
    public const int DefaultMaxMessageSizeBytes = 16 * 1024 * 1024;

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
        // Si prefieres leer los enums como texto al depurar en vez de números,
        // añade: Converters = { new JsonStringEnumConverter() }
    };

    public static async Task SendAsync<T>(
        Stream stream,
        T envelope,
        int maxMessageSizeBytes = DefaultMaxMessageSizeBytes,
        CancellationToken ct = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(stream);
        ArgumentNullException.ThrowIfNull(envelope);

        byte[] payload = JsonSerializer.SerializeToUtf8Bytes(envelope, JsonOptions);

        if (payload.Length == 0 || payload.Length > maxMessageSizeBytes)
        {
            throw new InvalidOperationException(
                $"El mensaje ({payload.Length} bytes) supera el límite permitido ({maxMessageSizeBytes} bytes).");
        }

        byte[] header = new byte[HeaderSize];
        BinaryPrimitives.WriteInt32BigEndian(header, payload.Length);

        await stream.WriteAsync(header, ct);
        await stream.WriteAsync(payload, ct);
        await stream.FlushAsync(ct); // Asegura el vaciado inmediato en Streams con búfer como SslStream
    }

    /// <summary>
    /// Lee la siguiente trama completa del Stream.
    /// Devuelve null únicamente si el extremo remoto cerró la conexión limpiamente antes del siguiente mensaje.
    /// </summary>
    public static async Task<T?> ReceiveAsync<T>(
        Stream stream,
        int maxMessageSizeBytes = DefaultMaxMessageSizeBytes,
        CancellationToken ct = default) where T : class
    {
        ArgumentNullException.ThrowIfNull(stream);

        byte[] header = new byte[HeaderSize];
        int headerRead = await stream.ReadAtLeastAsync(
            header,
            minimumBytes: HeaderSize,
            throwOnEndOfStream: false,
            cancellationToken: ct);

        if (headerRead == 0)
            return null; // Desconexión limpia en frontera entre mensajes

        if (headerRead < HeaderSize)
            throw new EndOfStreamException("Conexión cerrada a mitad de la cabecera.");

        int payloadLength = BinaryPrimitives.ReadInt32BigEndian(header);

        if (payloadLength <= 0 || payloadLength > maxMessageSizeBytes)
        {
            throw new InvalidDataException(
                $"Longitud de mensaje inválida o fuera de límite: {payloadLength} bytes.");
        }

        byte[] payload = new byte[payloadLength];
        await stream.ReadExactlyAsync(payload, ct);

        T? envelope = JsonSerializer.Deserialize<T>(payload, JsonOptions);
        return envelope ?? throw new InvalidDataException("El JSON recibido se deserializó a null.");
    }
}