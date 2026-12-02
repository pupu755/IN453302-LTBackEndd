using System.Text.Json;
using Confluent.Kafka;

namespace EduHub.MiniApi.Messaging;

/// <summary>Sự kiện phát lên Kafka sau khi lưu phiếu đăng ký mới (topic registration-created).</summary>
public record RegistrationCreated(
    int RegistrationId, int MemberId, string MemberEmail, int CourseId, string CourseTitle, DateTimeOffset OccurredAt);

public interface IRegistrationEventPublisher
{
    Task PublishAsync(RegistrationCreated evt, CancellationToken ct = default);
}

/// <summary>Kafka producer dùng chung một instance (Singleton) cho toàn bộ tiến trình API.</summary>
public sealed class KafkaRegistrationEventPublisher : IRegistrationEventPublisher, IDisposable
{
    private readonly string _topic;
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaRegistrationEventPublisher> _log;

    public KafkaRegistrationEventPublisher(IConfiguration config, ILogger<KafkaRegistrationEventPublisher> log)
    {
        _log = log;
        _topic = config["Kafka:Topic"] ?? "registration-created";

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = config["Kafka:BootstrapServers"] ?? "localhost:9092",
            Acks = Acks.All,
            MessageTimeoutMs = 5000 // Thất bại nhanh sau 5 giây nếu Kafka không phản hồi
        };
        _producer = new ProducerBuilder<string, string>(producerConfig).Build();
    }

    public async Task PublishAsync(RegistrationCreated evt, CancellationToken ct = default)
    {
        // Dùng MemberId làm key để mọi sự kiện của cùng thành viên đi vào cùng partition (giữ thứ tự)
        var message = new Message<string, string>
        {
            Key = evt.MemberId.ToString(),
            Value = JsonSerializer.Serialize(evt, JsonSerializerOptions.Web)
        };

        var delivery = await _producer.ProduceAsync(_topic, message, ct);
        _log.LogInformation("Đã phát sự kiện RegistrationCreated id={Id} lên topic {Topic} (partition {Partition}, offset {Offset})",
            evt.RegistrationId, delivery.Topic, delivery.Partition.Value, delivery.Offset.Value);
    }

    public void Dispose()
    {
        try
        {
            _producer.Flush(TimeSpan.FromSeconds(5));
        }
        catch (Exception ex)
        {
            _log.LogWarning(ex, "Lỗi khi flush Kafka producer lúc tắt ứng dụng.");
        }
        finally
        {
            _producer.Dispose();
        }
    }
}
