using System.Text.Json;
using Confluent.Kafka;
using Npgsql;

namespace EduHub.EmailWorker;

/// <summary>
/// Consumer lắng nghe topic registration-created và gửi email xác nhận (ghi log).
/// Đảm bảo idempotent bằng bảng email_log trong PostgreSQL.
/// </summary>
public sealed class EmailWorker(IConfiguration config, NpgsqlDataSource db, ILogger<EmailWorker> log)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Nhường luồng khởi động Host trước khi vào vòng lặp Consume() chặn luồng
        await Task.Yield();

        var topic = config["Kafka:Topic"] ?? "registration-created";
        var cfg = new ConsumerConfig
        {
            BootstrapServers = config["Kafka:BootstrapServers"] ?? "localhost:9092",
            GroupId = config["Kafka:GroupId"] ?? "email-service",
            EnableAutoCommit = false,
            AutoOffsetReset = AutoOffsetReset.Earliest
        };

        await EnsureEmailLogTableAsync(stoppingToken);

        using var consumer = new ConsumerBuilder<string, string>(cfg).Build();
        consumer.Subscribe(topic);
        log.LogInformation("EmailWorker đã kết nối Kafka ({Servers}), group {GroupId}, topic {Topic}.",
            cfg.BootstrapServers, cfg.GroupId, topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var record = consumer.Consume(stoppingToken);
                    if (record?.Message?.Value is null) continue;

                    var evt = JsonSerializer.Deserialize<RegistrationCreated>(record.Message.Value, JsonSerializerOptions.Web);
                    if (evt is not null)
                        await HandleAsync(evt, stoppingToken);

                    // Chỉ commit offset sau khi xử lý xong để đảm bảo at-least-once
                    consumer.Commit(record);
                }
                catch (ConsumeException ex)
                {
                    log.LogWarning(ex, "Lỗi tạm thời khi đọc message từ Kafka; sẽ thử lại sau 2 giây.");
                    await Task.Delay(TimeSpan.FromSeconds(2), stoppingToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Dừng bình thường khi host nhận tín hiệu tắt
        }
        finally
        {
            consumer.Close();
        }
    }

    private async Task EnsureEmailLogTableAsync(CancellationToken ct)
    {
        await using var cmd = db.CreateCommand("""
            CREATE TABLE IF NOT EXISTS email_log (
              registration_id INT PRIMARY KEY,
              sent_at         TIMESTAMPTZ NOT NULL DEFAULT now()
            );
            """);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    private async Task HandleAsync(RegistrationCreated evt, CancellationToken ct)
    {
        // Chèn vào email_log với ON CONFLICT DO NOTHING để chống gửi trùng email khi replay/rebalance
        await using var cmd = db.CreateCommand("""
            INSERT INTO email_log (registration_id)
            VALUES (@registrationId)
            ON CONFLICT (registration_id) DO NOTHING;
            """);
        cmd.Parameters.AddWithValue("registrationId", evt.RegistrationId);

        var inserted = await cmd.ExecuteNonQueryAsync(ct);
        if (inserted == 0)
        {
            log.LogInformation("Bỏ qua sự kiện trùng: registrationId={RegistrationId} (đã gửi trước đó)",
                evt.RegistrationId);
            return;
        }

        log.LogInformation("Gửi email xác nhận: registrationId={RegistrationId} tới {Email}, khoá \"{CourseTitle}\"",
            evt.RegistrationId, evt.MemberEmail, evt.CourseTitle);
    }
}
