
using core.data;

public record OperationResult<T>(
    ResponseStatus Status,
    bool Success,
    T data,
    string? message = null
){
    public bool IsSuccess => Success;
    public static OperationResult<T> Ok(ResponseStatus status, T? data) =>
        new(status, false, data);

    public static OperationResult<T> Fail(ResponseStatus status) =>
        new(status, false, default, ResponseStatusExtensions.GetLogDesc(status));
}

