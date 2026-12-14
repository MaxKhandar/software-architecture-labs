namespace LiveryGenerator.Domain.Errors;

// Ошибки сценария UC-11 «Оценить работу» (FR-13).

public sealed class InvalidScoreException(int value)
    : DomainException(ErrorKind.Validation, "invalid_score",
        $"Оценка должна быть от 1 до 5, получено {value}");

/// <summary>Работы нет, она приватная или скрыта модератором: для оценивающего её нет в каталоге.</summary>
public sealed class WorkNotFoundException(Guid workId)
    : DomainException(ErrorKind.NotFound, "work_not_found",
        $"Работа {workId} не найдена в каталоге");

public sealed class CannotRateOwnWorkException()
    : DomainException(ErrorKind.Forbidden, "own_work",
        "Свою работу оценить нельзя");

public sealed class AlreadyRatedException()
    : DomainException(ErrorKind.Conflict, "already_rated",
        "Вы уже оценили эту работу");
