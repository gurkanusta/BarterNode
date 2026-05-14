namespace BarterNode.Application.Common;

/// <summary>
/// Tüm Application katmanı operasyonları için standart sonuç sarmalayıcı.
/// Başarılı/başarısız durumları, hata mesajları ve veri taşıma işlevini üstlenir.
/// </summary>
public class Result
{
    public bool IsSuccess { get; }
    public string? ErrorMessage { get; }

    protected Result(bool isSuccess, string? errorMessage)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
    }

    public static Result Success() => new(true, null);
    public static Result Failure(string errorMessage) => new(false, errorMessage);
    public static Result<T> Success<T>(T data) => new(data, true, null);
    public static Result<T> Failure<T>(string errorMessage) => new(default, false, errorMessage);
}

/// <summary>
/// Veri taşıyan generic Result sarmalayıcı.
/// </summary>
public class Result<T> : Result
{
    public T? Data { get; }

    internal Result(T? data, bool isSuccess, string? errorMessage)
        : base(isSuccess, errorMessage)
    {
        Data = data;
    }
}
