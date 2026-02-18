using Confluent.Kafka;
using OrderApi.Model;
using System.Text.Json;

namespace OrderApi.Services
{
    public class KafkaProducer
    {
        private readonly ProducerConfig _config;

        public KafkaProducer()
        {
            _config = new ProducerConfig
            {
                BootstrapServers = "localhost:29092"
            };
        }

        public async Task SendMessageAsync(Order order)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:29092"
            };

            using var producer = new ProducerBuilder<Null, string>(config).Build();

            var message = new Message<Null, string>
            {
                Value = JsonSerializer.Serialize(order)
            };

            var result = await producer.ProduceAsync("order-topic", message);

            Console.WriteLine($"✅ Delivered to {result.TopicPartitionOffset}");

            producer.Flush(TimeSpan.FromSeconds(5));
        }

    }
}
