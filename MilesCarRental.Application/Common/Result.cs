namespace MilesCarRental.Application.Common;

/// <summary>
/// Resultado estándar para operaciones de aplicación (éxito/fracaso) con valor opcional.
/// Úsalo en Handlers/Services y deja que los Controllers traduzcan a códigos HTTP.
/// </summary>
public class Result
{
    /// <summary>
    /// Indica si la operación fue exitosa.
    /// </summary>
    public bool IsSuccess { get; protected set; }

    /// <summary>
    /// Lista de mensajes de error (en español) cuando la operación falla.
    /// </summary>
    public List<string> Errors { get; } = new();

    /// <summary>
    /// Crea un resultado exitoso sin valor.
    /// </summary>
    public static Result Success() => new() { IsSuccess = true };

    /// <summary>
    /// Crea un resultado fallido con uno o más mensajes de error.
    /// </summary>
    public static Result Failure(params string[] errors)
    {
        var r = new Result { IsSuccess = false };
        if (errors != null)
            r.Errors.AddRange(errors);
        return r;
    }
}

/// <summary>
/// Resultado genérico con valor en caso de éxito.
/// </summary>
public sealed class Result<T> : Result
{
    /// <summary>
    /// Valor de retorno cuando la operación es exitosa.
    /// </summary>
    public T? Value { get; private set; }

    private Result() { }

    /// <summary>
    /// Crea un resultado exitoso con valor.
    /// </summary>
    public static Result<T> Success(T value) => new() { IsSuccess = true, Value = value };

    /// <summary>
    /// Crea un resultado fallido con uno o más mensajes de error.
    /// </summary>
    public static Result<T> Failure(params string[] errors)
    {
        var r = new Result<T> { IsSuccess = false };
        if (errors != null)
            r.Errors.AddRange(errors);
        return r;
    }
}
