using Microsoft.AspNetCore.Mvc;
using AnimalShop.API.Models;
using AnimalShop.API.Data;

namespace AnimalShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        [HttpGet("dashboard")]
        public ActionResult<object> GetDashboard()
        {
            var stats = AnimalShopData.GetDashboardStats();
            return Ok(stats);
        }

        [HttpGet("users")]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            var users = AnimalShopData.GetUsers();
            // Remove password hashes before sending
            var safeUsers = users.Select(u => new User
            {
                Id = u.Id,
                Username = u.Username,
                Email = u.Email,
                FullName = u.FullName,
                Phone = u.Phone,
                Address = u.Address,
                Role = u.Role,
                CreatedDate = u.CreatedDate,
                IsActive = u.IsActive
            });
            return Ok(safeUsers);
        }

        [HttpPut("orders/{id}/status")]
        public IActionResult UpdateOrderStatus(int id, [FromBody] OrderStatusUpdate update)
        {
            var result = AnimalShopData.UpdateOrderStatus(id, update.Status);
            if (!result)
            {
                return NotFound(new { message = "Không tìm thấy đơn hàng" });
            }
            return Ok(new { message = "Cập nhật trạng thái thành công" });
        }

        [HttpGet("animals/low-stock")]
        public ActionResult<IEnumerable<Animal>> GetLowStockAnimals()
        {
            var animals = AnimalShopData.GetAnimals()
                .Where(a => a.Stock <= 5 && a.Stock > 0)
                .OrderBy(a => a.Stock)
                .ToList();
            return Ok(animals);
        }

        [HttpGet("animals/out-of-stock")]
        public ActionResult<IEnumerable<Animal>> GetOutOfStockAnimals()
        {
            var animals = AnimalShopData.GetAnimals()
                .Where(a => a.Stock == 0)
                .ToList();
            return Ok(animals);
        }
    }

    public class OrderStatusUpdate
    {
        public OrderStatus Status { get; set; }
    }
}
