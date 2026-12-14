using System.Text.Json;
using LiveryGenerator.Application.Abstractions;
using LiveryGenerator.Application.Events;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;

namespace LiveryGenerator.Infrastructure.Messaging;

/// <summary>
/// Компонент EventPublisher: публикует события в RabbitMQ по AMQP 0-9-1.
/// Ключ маршрутизации — имя типа события (WorkEnteredTop100, WorkHidden, ...),
/// поэтому для нового события этот класс менять не нужно.
/// </summary>
public sealed class RabbitMqEventPublisher : IEventPublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly string _exchange;
    private readonly object _sync = new(); // канал RabbitMQ нельзя использовать из нескольких потоков сразу

    public RabbitMqEventPublisher(IOptions<RabbitMqOptions> options)
    {
        _exchange = options.Value.Exchange;
        var factory = new ConnectionFactory { Uri = new Uri(options.Value.Uri), ClientProvidedName = "backend-api" };
        _connection = factory.CreateConnection();
        _channel = _connection.CreateModel();
        _channel.ExchangeDeclare(_exchange, ExchangeType.Topic, durable: true);
        _channel.ConfirmSelect(); // брокер подтверждает приём каждого сообщения
    }

    public Task PublishAsync(IIntegrationEvent @event, CancellationToken ct)
    {
        var eventType = @event.GetType();
        var routingKey = eventType.Name;
        var body = JsonSerializer.SerializeToUtf8Bytes(@event, eventType);

        lock (_sync)
        {
            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true; // событие переживёт перезапуск брокера
            properties.ContentType = "application/json";
            properties.MessageId = @event.EventId.ToString();
            properties.Type = routingKey;

            _channel.BasicPublish(_exchange, routingKey, properties, body);
            _channel.WaitForConfirmsOrDie(TimeSpan.FromSeconds(5));
        }

        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _channel.Dispose();
        _connection.Dispose();
    }
}
