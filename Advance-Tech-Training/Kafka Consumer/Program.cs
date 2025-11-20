//// See https://aka.ms/new-console-template for more information
////Console.WriteLine("Hello, World!");
//using System;
//using System.Text.Json;
//using System.Threading.Tasks;
//using Confluent.Kafka;
//using Kafka_Consumer.Model;

//class Program
//{

//    static async Task Main()
//    {
//        var config = new ConsumerConfig
//        {
//            BootstrapServers = "localhost:9092",
//            GroupId = "my-consumer-group",
//            AutoOffsetReset = AutoOffsetReset.Earliest
//        };

//        using var consumer = new ConsumerBuilder<Null, string>(config).Build();
//        consumer.Subscribe("my-orders-topic");

//        consumer.Subscribe("my-second-topic");

//        Console.WriteLine("Consumer started. Press Ctrl+C to exit.");

//        try
//        {
//            //while (true)
//            //{
//            //    var consumeResult = consumer.Consume();
//            //    Console.WriteLine($"Consumed message '{consumeResult.Message.Value}' at: '{consumeResult.TopicPartitionOffset}'.");
//            //    consumer.Commit(consumeResult);
//            //}
//            while (true)
//            {
//                var consumeResult = consumer.Consume();
//                string jsonOrder = consumeResult.Message.Value;

//                var order = JsonSerializer.Deserialize<Order>(jsonOrder);

//                Console.WriteLine($"Received order for product: {order.ProductName}, ID: {order.OrderId}");
//                consumer.Commit(consumeResult);
//            }
//        }
//        catch (OperationCanceledException)
//        {
//            // Triggered when Ctrl+C is pressed
//        }
//        finally
//        {
//            consumer.Close();
//        }
//    }
//}

// Program.cs - Kafka_Consumer (final version for Chapter 5)
//using Confluent.Kafka;
//using System.Text.Json;
//using System;

//Console.Title = "Kafka Consumer - Chapter 5 Demo";
//Console.ForegroundColor = ConsoleColor.Cyan;
//Console.WriteLine("Kafka Consumer - Chapter 5 (Topics, Partitions, Ordering, Compaction)");
//Console.WriteLine("=================================================================");
//Console.ResetColor();

//Console.WriteLine("Choose what you want to observe:");
//Console.WriteLine("1 → user-events-topic        (Key-based ordering + partitions)");
//Console.WriteLine("2 → user-state-compacted     (Log Compaction in action - only latest per key)");
//Console.Write("Enter 1 or 2: ");

//var choice = Console.ReadLine();
//var topic = choice == "2" ? "user-state-compacted" : "user-events-topic";

//var config = new ConsumerConfig
//{
//    BootstrapServers = "localhost:9092",
//    GroupId = "chapter5-demo-group",
//    AutoOffsetReset = AutoOffsetReset.Earliest,
//    EnableAutoCommit = false,           // We commit manually for clear visibility
//    EnablePartitionEof = false
//};

//using var consumer = new ConsumerBuilder<string, string>(config)
//    .SetKeyDeserializer(Deserializers.Utf8)
//    .SetValueDeserializer(Deserializers.Utf8)
//    .Build();

//consumer.Subscribe(topic);

//Console.WriteLine($"\nSubscribed to: {topic}");
//Console.WriteLine("Waiting for messages... (You can run multiple consumers to see parallelism)\n");

//try
//{
//    while (true)
//    {
//        var cr = consumer.Consume();

//        if (topic == "user-state-compacted")
//        {
//            // Log Compaction Demo - only latest state per user
//            try
//            {
//                var json = JsonDocument.Parse(cr.Message.Value);
//                var address = json.RootElement.GetProperty("Address").GetString();
//                var updatedAt = json.RootElement.GetProperty("UpdatedAt").GetDateTime();

//                Console.ForegroundColor = ConsoleColor.Green;
//                Console.WriteLine($"[COMPACTED STATE] User: {cr.Message.Key,-10} " +
//                                  $"| Latest Address: {address,-20} " +
//                                  $"| Updated: {updatedAt:HH:mm:ss} " +
//                                  $"| Partition: {cr.Partition.Value,2} Offset: {cr.Offset}");
//                Console.ResetColor();
//            }
//            catch { Console.WriteLine($"[COMPACTED] Raw: {cr.Message.Value}"); }
//        }
//        else
//        {
//            // Normal event topic - show ordering and partition distribution
//            Console.WriteLine($"[EVENT] Part:{cr.Partition.Value,2} " +
//                              $"| Off:{cr.Offset,6} " +
//                              $"| Key:{(string.IsNullOrEmpty(cr.Message.Key) ? "<null>" : cr.Message.Key),-10} " +
//                              $"| → {cr.Message.Value}");
//        }

//        consumer.Commit(cr); // manual commit
//    }
//}
//catch (OperationCanceledException)
//{
//    // Ctrl+C
//}
//finally
//{
//    consumer.Close();
//    Console.WriteLine("Consumer closed.");
//}


// Program.cs
using Kafka_Consumer;

Console.WriteLine("Chapter 6 - Consumer Groups & Offset Management Demo");
Console.WriteLine("Start multiple terminal windows to see scaling & rebalancing!\n");

// Just one line to start everything
Chapter6Consumer.Start();

Console.WriteLine("\nConsumer stopped.");

