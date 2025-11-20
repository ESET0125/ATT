using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Confluent.Kafka;

namespace Kafka_Consumer;

public class ConsumerService
{
    private readonly IConsumer<string, string> _consumer;

    public ConsumerService()
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "demo-consumer-group",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false // we'll commit manually for clarity
        };

        _consumer = new ConsumerBuilder<string, string>(config)
            .SetKeyDeserializer(Deserializers.Utf8)
            .SetValueDeserializer(Deserializers.Utf8)
            .Build();
    }

    public void StartConsuming(string topic)
    {
        _consumer.Subscribe(topic);

        Console.WriteLine($"Subscribed to: {topic}");
        Console.WriteLine("Waiting for messages... (Press Ctrl+C to stop)\n");

        try
        {
            while (true)
            {
                var consumeResult = _consumer.Consume(CancellationToken.None);

                if (topic.Contains("compacted"))
                {
                    // For compacted topic - show only latest state per key
                    var state = JsonSerializer.Deserialize<JsonElement>(consumeResult.Message.Value);
                    var address = state.GetProperty("Address").GetString();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"[COMPACTED] User: {consumeResult.Message.Key} " +
                                      $"→ Latest Address: {address} " +
                                      $"(Partition: {consumeResult.Partition}, Offset: {consumeResult.Offset})");
                    Console.ResetColor();
                }
                else
                {
                    // Normal event topic - show ordering
                    Console.WriteLine($"[EVENT] Partition:{consumeResult.Partition.Value,2} " +
                                      $"| Offset:{consumeResult.Offset,6} " +
                                      $"| Key:{consumeResult.Message.Key?.PadRight(10)} " +
                                      $"| Value: {consumeResult.Message.Value}");
                }

                _consumer.Commit(consumeResult);
            }
        }
        catch (OperationCanceledException)
        {
            // Graceful shutdown
        }
        finally
        {
            _consumer.Close();
        }
    }
}