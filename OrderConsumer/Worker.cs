using Confluent.Kafka;
using OrderConsumer.Models;
using System.Text.Json;

namespace OrderConsumer
{
    public class Worker : BackgroundService
    {
        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            return Task.Run(() =>
            {
                var config = new ConsumerConfig
                {
                    BootstrapServers = "localhost:29092",
                    GroupId = Guid.NewGuid().ToString(), // always new group
                    AutoOffsetReset = AutoOffsetReset.Earliest,
                    EnableAutoCommit = true
                };

                using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();

                consumer.Subscribe("order-topic");

                Console.WriteLine("🟢 Consumer started and waiting...");

                while (!stoppingToken.IsCancellationRequested)
                {
                    try
                    {
                        var result = consumer.Consume(stoppingToken);

                        Console.WriteLine("🔥 Message received:");
                        Console.WriteLine(result.Message.Value);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                    }
                }
            });
        }
    }
}
