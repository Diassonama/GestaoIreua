namespace IREUA.Application.Common;

public sealed class HandlerResult<T>
{
    public bool Succeeded { get; }
    public T? Data { get; }
    public IReadOnlyDictionary<string, string[]> Errors { get; }

    private HandlerResult(bool succeeded, T? data, IReadOnlyDictionary<string, string[]> errors)
    {
        Succeeded = succeeded;
        Data = data;
        Errors = errors;
    }

    public static HandlerResult<T> Success(T data)
        => new(true, data, new Dictionary<string, string[]>());

    public static HandlerResult<T> Failure(IDictionary<string, string[]> errors)
        => new(false, default, new Dictionary<string, string[]>(errors));
}
