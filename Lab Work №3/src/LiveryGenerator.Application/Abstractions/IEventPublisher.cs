using LiveryGenerator.Application.Events;

namespace LiveryGenerator.Application.Abstractions;

/// <summary>
/// Публикует события для сервиса уведомлений (FR-16).
/// Контракт для всех реализаций: метод завершается, когда событие принято к доставке;
/// если принять его не удалось, бросается исключение. Других побочных эффектов нет.
/// </summary>
public interface IEventPublisher
{
    Task PublishAsync(IIntegrationEvent @event, CancellationToken ct);
}
