using Microsoft.AspNetCore.Mvc;
using AnimalShop.API.Models;
using AnimalShop.API.Data;

namespace AnimalShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetOrders([FromQuery] int? userId = null)
        {
            if (userId.HasValue)
            {
                return Ok(AnimalShopData.GetOrdersByUserId(userId.Value));
            }
            return Ok(AnimalShopData.GetOrders());
        }

        [HttpGet("{id}")]
        public ActionResult<Order> GetOrder(int id)
        {
            var order = AnimalShopData.GetOrderById(id);
            if (order == null)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng" });
            }
            return Ok(order);
        }

        [HttpGet("user/{userId}")]
        public ActionResult<IEnumerable<Order>> GetOrdersByUser(int userId)
        {
            var orders = AnimalShopData.GetOrdersByUserId(userId);
            return Ok(orders);
        }

        [HttpPost]
        public ActionResult<Order> CreateOrder(Order order)
        {
            // Validate stock
            foreach (var item in order.OrderItems)
            {
                var animal = AnimalShopData.GetAnimalById(item.AnimalId);
                if (animal == null)
                {
                    return BadRequest(new { message = $"Không tìm thấy động vật ID {item.AnimalId}" });
                }
                if (animal.Stock < item.Quantity)
                {
                    return BadRequest(new { message = $"Không đủ hàng cho {animal.Name}" });
                }
            }

            // Update stock
            foreach (var item in order.OrderItems)
            {
                var animal = AnimalShopData.GetAnimalById(item.AnimalId);
                if (animal != null)
                {
                    animal.Stock -= item.Quantity;
                    if (animal.Stock == 0)
                    {
                        animal.IsAvailable = false;
                    }
                }
            }

            var newOrder = AnimalShopData.AddOrder(order);
            return CreatedAtAction(nameof(GetOrder), new { id = newOrder.Id }, newOrder);
        }
    }
}
