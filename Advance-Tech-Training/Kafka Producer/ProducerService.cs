using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Confluent.Kafka;
using Kafka_Producer.Model;

namespace Kafka_Producer;

public class ProducerService
{
    private readonly IProducer<string, string> _producer;

    public ProducerService()
    {
        var config = new ProducerConfig
        {
            BootstrapServers = "localhost:9092",
            Acks = Acks.All
        };

        _producer = new ProducerBuilder<string, string>(config)
            .SetKeySerializer(Serializers.Utf8)
            .SetValueSerializer(Serializers.Utf8)
            .Build();
    }

    public async Task SendUserEvent(UserEvent e)
    {
        var message = new Message<string, string>
        {
            Key = e.UserId,                           // Key = ordering guarantee
            Value = JsonSerializer.Serialize(e)
        };

        var dr = await _producer.ProduceAsync("user-events-topic", message);
        Console.WriteLine($"Produced → {dr.TopicPartitionOffset} | User:{e.UserId}");
    }

    public async Task SendUserState(string userId, string address)
    {
        await _producer.ProduceAsync("user-state-compacted", new Message<string, string>
        {
            Key = userId,
            Value = JsonSerializer.Serialize(new { UserId = userId, Address = address, UpdatedAt = DateTime.UtcNow })
        });
        Console.WriteLine($"State updated (compacted) → {userId}");
    }
}