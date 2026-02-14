using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderApi.Model;
using OrderApi.Services;

namespace OrderApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly KafkaProducer _producer;

        public OrderController(KafkaProducer producer)
        {
            _producer = producer;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Order order)
        {
            order.OrderId = Guid.NewGuid();

            await _producer.SendMessageAsync(order);

            return Ok("Order Sent To Kafka");
        }
    }
}
