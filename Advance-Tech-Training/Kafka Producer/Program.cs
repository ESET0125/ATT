//// See https://aka.ms/new-console-template for more information
//using Confluent.Kafka;

//using System;
//using System.Threading.Tasks;
//using Confluent.Kafka;
//using Kafka_Producer.Model;
//using System.Text.Json;

//class Program
//{
//    static async Task Main()
//    {
//        var config = new ProducerConfig
//        {
//            BootstrapServers = "localhost:9092"
//        };

//        using var producer = new ProducerBuilder<Null, string>(config).Build();
//        var order = new Order { OrderId = 123, ProductName = "Laptop", Price = 1200.50m };
//        string jsonOrder = JsonSerializer.Serialize(order);

//        try
//        {
//            var deliveryReport = await producer.ProduceAsync(
//                "my-second-topic",
//                new Message<Null, string> { Value = jsonOrder }
//            );

//            Console.WriteLine($"Message sent to partition: {deliveryReport.Partition}, offset: {deliveryReport.Offset}");
//        }
//        catch (ProduceException<Null, string> e)
//        {
//            Console.WriteLine($"Delivery failed: {e.Error.Reason}");
//        }

//        producer.Flush(TimeSpan.FromSeconds(10));
//    }
//}

// Program.cs (Producer Console App)
using Kafka_Producer;
using Kafka_Producer.Model;

Console.WriteLine("Kafka Producer Demo - Chapter 5");
Console.WriteLine("Starting...");

// 1. First ensure topics exist
var topicCreator = new TopicCreator();
await topicCreator.EnsureTopicsAsync();

var producerService = new ProducerService();

// 2. Demo 1: Send ordered user events (same key → same partition → order preserved)
Console.WriteLine("\nSending 10 ordered events for user-101...");
for (int i = 1; i <= 10; i++)
{
    var userEvent = new UserEvent
    {
        UserId = "user-101",
        EventType = "PageView",
        Page = $"/product/laptop-{i}",
        Timestamp = DateTime.UtcNow
    };
    await producerService.SendUserEvent(userEvent);
    await Task.Delay(300);
}

Console.WriteLine("\nSending events for different users (different keys → different partitions)...");
await producerService.SendUserEvent(new UserEvent { UserId = "user-202", EventType = "Purchase", Page = "Checkout", Timestamp = DateTime.UtcNow });
await producerService.SendUserEvent(new UserEvent { UserId = "user-303", EventType = "Login", Page = "Dashboard", Timestamp = DateTime.UtcNow });

// 3. Demo 2: Log Compaction in action
Console.WriteLine("\nDemonstrating Log Compaction on user-state-compacted topic...");
var addresses = new[] { "123 Main St", "456 Elm St", "789 Oak Ave", "321 Pine Rd", "555 Cedar Ln" };

foreach (var address in addresses)
{
    await producerService.SendUserState("alice", address);
    Console.WriteLine($"Updated Alice's address → {address}");
    await Task.Delay(1000);
}

Console.WriteLine("\nAll messages sent! Now run the Consumer app to see ordering + compaction magic");
Console.WriteLine("Press any key to exit...");
Console.ReadKey();