using LiveryGenerator.Domain.Errors;

namespace LiveryGenerator.Application.Errors;

/// <summary>
/// Данные изменил параллельный запрос, например игрок дважды быстро нажал «Оценить».
/// Изменения не сохранены, клиент может повторить действие.
/// </summary>
public sealed class ConcurrentChangeException()
    : DomainException(ErrorKind.Conflict, "concurrent_change",
        "Данные изменились во время запроса. Повторите действие");
