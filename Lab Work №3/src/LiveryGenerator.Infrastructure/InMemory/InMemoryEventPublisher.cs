using System.Collections.Concurrent;
using System.Text.Encodings.Web;
using System.Text.Json;
using LiveryGenerator.Application.Abstractions;
using LiveryGenerator.Application.Events;
using Microsoft.Extensions.Logging;

namespace LiveryGenerator.Infrastructure.InMemory;

/// <summary>
/// Публикатор для запуска без RabbitMQ: сохраняет событие в памяти и пишет его в журнал.
/// Выполняет тот же контракт IEventPublisher, что и RabbitMqEventPublisher,
/// поэтому RatingService работает с ним без изменений (LSP).
/// </summary>
public sealed class InMemoryEventPublisher(ILogger<InMemoryEventPublisher> logger) : IEventPublisher
{
    private static readonly JsonSerializerOptions ReadableJson =
        new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }; // кириллица в журнале без \u-кодов

    public ConcurrentQueue<IIntegrationEvent> Published { get; } = new();

    public Task PublishAsync(IIntegrationEvent @event, CancellationToken ct)
    {
        Published.Enqueue(@event);
        logger.LogInformation("Событие {EventType} опубликовано: {Payload}",
            @event.GetType().Name, JsonSerializer.Serialize(@event, @event.GetType(), ReadableJson));
        return Task.CompletedTask;
    }
}
