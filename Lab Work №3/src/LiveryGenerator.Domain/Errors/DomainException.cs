namespace LiveryGenerator.Domain.Errors;

/// <summary>Вид ошибки. По нему слой API выбирает HTTP-статус.</summary>
public enum ErrorKind
{
    Validation,
    NotFound,
    Forbidden,
    Conflict,
}

/// <summary>
/// Нарушено деловое правило. Все ошибки предметной области наследуются от этого класса,
/// поэтому API обрабатывает их в одном месте (DomainExceptionHandler).
/// </summary>
public abstract class DomainException(ErrorKind kind, string code, string message) : Exception(message)
{
    public ErrorKind Kind { get; } = kind;

    /// <summary>Короткий код ошибки для клиента, например <c>already_rated</c>.</summary>
    public string Code { get; } = code;
}
