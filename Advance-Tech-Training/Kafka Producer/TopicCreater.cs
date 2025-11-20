using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confluent.Kafka;
using Confluent.Kafka.Admin;


namespace Kafka_Producer;

public class TopicCreator
{
    private readonly string _bootstrapServers = "localhost:9092";

    public async Task EnsureTopicsAsync()
    {
        var config = new AdminClientConfig { BootstrapServers = _bootstrapServers };
        using var admin = new AdminClientBuilder(config).Build();

        var specs = new[]
        {
            new TopicSpecification
            {
                Name = "user-events-topic",
                NumPartitions = 6,
                ReplicationFactor = 1,
                Configs = new Dictionary<string, string> { { "retention.ms", "604800000" } } // 7 days
            },
            new TopicSpecification
            {
                Name = "user-state-compacted",
                NumPartitions = 4,
                ReplicationFactor = 1,
                Configs = new Dictionary<string, string>
                {
                    { "cleanup.policy", "compact" },
                    { "min.cleanable.dirty.ratio", "0.01" }
                }
            }
        };

        try
        {
            await admin.CreateTopicsAsync(specs);
            Console.WriteLine("Topics created or already exist");
        }
        catch (CreateTopicsException e)
        {
            foreach (var r in e.Results)
                Console.WriteLine(r.Error.IsError ? r.Error.Reason : $"{r.Topic} ready");
        }
    }
}