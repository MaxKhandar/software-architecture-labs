namespace LiveryGenerator.Infrastructure.Messaging;

public sealed class RabbitMqOptions
{
    public const string Section = "RabbitMq";

    public string Uri { get; set; } = "amqp://guest:guest@localhost:5672";

    /// <summary>Обменник, из которого сервис уведомлений забирает события в свою очередь.</summary>
    public string Exchange { get; set; } = "livery.events";
}
