namespace UCB.Practicas.Shared.Results;

/// <summary>
/// Resultado de una operación de aplicación sin valor de retorno.
/// Permite expresar éxito/fallo sin usar excepciones para flujos esperados.
/// </summary>
public class Result
{
    protected Result(bool isSuccess, string? error)
    {
        if (isSuccess && error is not null)
        {
            throw new InvalidOperationException("Un resultado exitoso no puede contener un error.");
        }

        if (!isSuccess && string.IsNullOrWhiteSpace(error))
        {
            throw new InvalidOperationException("Un resultado fallido debe contener un error.");
        }

        IsSuccess = isSuccess;
        Error = error;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public string? Error { get; }

    public static Result Success() => new(true, null);

    public static Result Failure(string error) => new(false, error);

    public static Result<T> Success<T>(T value) => new(value, true, null);

    public static Result<T> Failure<T>(string error) => new(default, false, error);
}

/// <summary>Resultado de una operación que devuelve un valor.</summary>
public sealed class Result<T> : Result
{
    internal Result(T? value, bool isSuccess, string? error)
        : base(isSuccess, error) => Value = value;

    public T? Value { get; }
}
