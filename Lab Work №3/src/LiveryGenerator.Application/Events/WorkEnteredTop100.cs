namespace LiveryGenerator.Application.Events;

/// <summary>Работа впервые вошла в топ-100 каталога. Письмо получает автор работы (FR-16).</summary>
public sealed record WorkEnteredTop100(
    Guid EventId,
    DateTimeOffset OccurredAt,
    Guid WorkId,
    string WorkTitle,
    Guid AuthorId,
    string AuthorEmail,
    int Place) : IIntegrationEvent;
