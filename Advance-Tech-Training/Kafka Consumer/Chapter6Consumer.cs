//Chapter 6: Consumer Groups & Offset Handling
//6.1 Understanding Consumer Groups
//6.2 Auto vs Manual Offset Commit
//6.3 Offset Storage and Recovery
//6.4 Consumer Rebalancing
//6.5 Best Practices in Scalable Consumer Design


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confluent.Kafka;
using static Confluent.Kafka.ConfigPropertyNames;

namespace Kafka_Consumer;

public static class Chapter6Consumer
{
    public static void Start()
    {
        var config = new ConsumerConfig
        {
            BootstrapServers = "localhost:9092",
            GroupId = "chapter6-demo-group",        // All instances with this ID = one team
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false                // Manual commit = safe & reliable
        };

        var consumerBuilder = new ConsumerBuilder<Ignore, string>(config)
            .SetPartitionsAssignedHandler((c, partitions) =>
                Console.WriteLine($"Assigned partitions: {string.Join(", ", partitions.Select(p => p.Partition.Value))}"))
            .SetPartitionsRevokedHandler((c, partitions) =>
                Console.WriteLine($"Revoked partitions → REBALANCING! {string.Join(", ", partitions.Select(p => p.Partition.Value))}"));

        using var consumer = consumerBuilder.Build();

        consumer.Subscribe("orders-topic"); // your 8-partition topic

        Console.WriteLine($"\nConsumer started - Instance ID: {Environment.ProcessId}");
        Console.WriteLine("Waiting for messages... (Ctrl+C to stop gracefully)\n");

        var cts = new CancellationTokenSource();
        Console.CancelKeyPress += (_, e) =>
        {
            e.Cancel = true; // prevent instant kill
            cts.Cancel();
            Console.WriteLine("\nGraceful shutdown requested...");
        };

        try
        {
            while (!cts.IsCancellationRequested)
            {
                var result = consumer.Consume(cts.Token);

                // Simulate real work
                Thread.Sleep(50);

                Console.WriteLine($"[Partition:{result.Partition.Value,2}] " +
                                  $"Offset:{result.Offset,6} → {result.Message.Value}");

                // Manual commit - only after successful processing
                consumer.Commit(result);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected on Ctrl+C
        }
        finally
        {
            consumer.Close();
            Console.WriteLine("Consumer closed cleanly - all offsets committed");
        }
    }
}