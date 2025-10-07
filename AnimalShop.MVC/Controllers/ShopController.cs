using Microsoft.AspNetCore.Mvc;
using AnimalShop.MVC.Models;
using AnimalShop.MVC.Services;

namespace AnimalShop.MVC.Controllers
{
    public class ShopController : Controller
    {
        private readonly AnimalApiService _apiService;
        private const string CartSessionKey = "ShoppingCart";

        public ShopController(AnimalApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index(string? category)
        {
            var animals = await _apiService.GetAnimalsAsync(category);
            var categories = await _apiService.GetCategoriesAsync();
            
            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = category;
            
            return View(animals);
        }

        public async Task<IActionResult> Details(int id)
        {
            var animal = await _apiService.GetAnimalByIdAsync(id);
            if (animal == null)
            {
                return NotFound();
            }

            // Get reviews and stats
            var reviews = await _apiService.GetReviewsAsync(id);
            var stats = await _apiService.GetReviewStatsAsync(id);

            ViewBag.Reviews = reviews;
            ViewBag.ReviewStats = stats;

            return View(animal);
        }

        [HttpPost]
        public async Task<IActionResult> AddReview(int animalId, int rating, string comment)
        {
            var userJson = HttpContext.Session.GetString("CurrentUser");
            if (string.IsNullOrEmpty(userJson))
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đánh giá";
                return RedirectToAction("Login", "Account", new { returnUrl = $"/Shop/Details/{animalId}" });
            }

            var user = System.Text.Json.JsonSerializer.Deserialize<User>(userJson);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var review = new Review
            {
                AnimalId = animalId,
                UserId = user.Id,
                UserName = user.FullName,
                Rating = rating,
                Comment = comment
            };

            var success = await _apiService.CreateReviewAsync(review);
            if (success)
            {
                TempData["SuccessMessage"] = "Đánh giá của bạn đã được gửi!";
            }
            else
            {
                TempData["ErrorMessage"] = "Không thể gửi đánh giá. Vui lòng thử lại!";
            }

            return RedirectToAction("Details", new { id = animalId });
        }

        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToAction(nameof(Index));
            }

            var animals = await _apiService.SearchAnimalsAsync(keyword);
            ViewBag.Keyword = keyword;
            return View("Index", animals);
        }

        public IActionResult Wishlist()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int animalId, int quantity = 1)
        {
            var animal = await _apiService.GetAnimalByIdAsync(animalId);
            if (animal == null)
            {
                return NotFound();
            }

            var cart = GetCart();
            var existingItem = cart.FirstOrDefault(c => c.Animal.Id == animalId);

            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    Animal = animal,
                    Quantity = quantity
                });
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        public IActionResult Cart()
        {
            var cart = GetCart();
            return View(cart);
        }

        [HttpPost]
        public IActionResult UpdateCart(int animalId, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.Animal.Id == animalId);

            if (item != null)
            {
                if (quantity <= 0)
                {
                    cart.Remove(item);
                }
                else
                {
                    item.Quantity = quantity;
                }
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int animalId)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(c => c.Animal.Id == animalId);

            if (item != null)
            {
                cart.Remove(item);
            }

            SaveCart(cart);
            return RedirectToAction(nameof(Cart));
        }

        public IActionResult Checkout()
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Cart));
            }

            return View(cart);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string customerName, string customerEmail, 
            string customerPhone, string shippingAddress)
        {
            var cart = GetCart();
            if (!cart.Any())
            {
                return RedirectToAction(nameof(Cart));
            }

            var order = new Order
            {
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                CustomerPhone = customerPhone,
                ShippingAddress = shippingAddress,
                TotalAmount = cart.Sum(c => c.TotalPrice),
                OrderItems = cart.Select(c => new OrderItem
                {
                    AnimalId = c.Animal.Id,
                    AnimalName = c.Animal.Name,
                    Quantity = c.Quantity,
                    Price = c.Animal.Price
                }).ToList()
            };

            var result = await _apiService.CreateOrderAsync(order);
            
            if (result != null)
            {
                ClearCart();
                return View("OrderSuccess", result);
            }

            ViewBag.Error = "Không thể tạo đơn hàng. Vui lòng thử lại.";
            return View("Checkout", cart);
        }

        private List<CartItem> GetCart()
        {
            var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(CartSessionKey);
            return cart ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetObjectAsJson(CartSessionKey, cart);
        }

        private void ClearCart()
        {
            HttpContext.Session.Remove(CartSessionKey);
        }

        public IActionResult ManageImages()
        {
            return View();
        }
    }

    // Extension methods for Session
    public static class SessionExtensions
    {
        public static void SetObjectAsJson(this ISession session, string key, object value)
        {
            session.SetString(key, System.Text.Json.JsonSerializer.Serialize(value));
        }

        public static T? GetObjectFromJson<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : System.Text.Json.JsonSerializer.Deserialize<T>(value);
        }
    }
}
