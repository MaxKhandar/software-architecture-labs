namespace LiveryGenerator.Application.Events;

/// <summary>
/// Событие, которое уходит из Backend API в другие контейнеры через брокер сообщений.
/// Ключ маршрутизации — имя типа события, поэтому новое событие не требует правок публикатора.
/// </summary>
public interface IIntegrationEvent
{
    /// <summary>Уникальный идентификатор: по нему сервис уведомлений не отправит одно письмо дважды.</summary>
    Guid EventId { get; }

    DateTimeOffset OccurredAt { get; }
}
