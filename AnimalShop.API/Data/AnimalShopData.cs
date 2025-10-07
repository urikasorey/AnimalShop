using AnimalShop.API.Models;

namespace AnimalShop.API.Data
{
    public class AnimalShopData
    {
        private static List<Animal> _animals = new List<Animal>
        {
            new Animal
            {
                Id = 1,
                Name = "Chó Golden Retriever",
                Species = "Dog",
                Category = "Chó",
                Price = 15000000,
                Age = 3,
                Description = "Chó Golden Retriever thuần chủng, thân thiện và trung thành",
                ImageUrl = "/images/golden-retriever.jpg",
                Stock = 5,
                IsAvailable = true
            },
            new Animal
            {
                Id = 2,
                Name = "Mèo Ba Tư",
                Species = "Cat",
                Category = "Mèo",
                Price = 8000000,
                Age = 2,
                Description = "Mèo Ba Tư lông dài, hiền lành và đáng yêu",
                ImageUrl = "/images/persian-cat.jpg",
                Stock = 3,
                IsAvailable = true
            },
            new Animal
            {
                Id = 3,
                Name = "Thỏ Hà Lan",
                Species = "Rabbit",
                Category = "Thỏ",
                Price = 500000,
                Age = 1,
                Description = "Thỏ Hà Lan nhỏ xinh, dễ nuôi",
                ImageUrl = "/images/dutch-rabbit.jpg",
                Stock = 10,
                IsAvailable = true
            },
            new Animal
            {
                Id = 4,
                Name = "Chó Husky",
                Species = "Dog",
                Category = "Chó",
                Price = 12000000,
                Age = 4,
                Description = "Chó Husky mắt xanh, năng động và thông minh",
                ImageUrl = "/images/husky.jpg",
                Stock = 2,
                IsAvailable = true
            },
            new Animal
            {
                Id = 5,
                Name = "Mèo Anh Lông Ngắn",
                Species = "Cat",
                Category = "Mèo",
                Price = 6000000,
                Age = 1,
                Description = "Mèo Anh lông ngắn, màu xám xanh đẹp",
                ImageUrl = "/images/british-shorthair.jpg",
                Stock = 4,
                IsAvailable = true
            },
            new Animal
            {
                Id = 6,
                Name = "Hamster Syrian",
                Species = "Hamster",
                Category = "Chuột Hamster",
                Price = 150000,
                Age = 0,
                Description = "Hamster Syrian màu vàng cam, dễ thương",
                ImageUrl = "/images/syrian-hamster.jpg",
                Stock = 15,
                IsAvailable = true
            }
        };

        private static List<Category> _categories = new List<Category>
        {
            new Category { Id = 1, Name = "Chó", Description = "Các giống chó cảnh" },
            new Category { Id = 2, Name = "Mèo", Description = "Các giống mèo cảnh" },
            new Category { Id = 3, Name = "Thỏ", Description = "Các giống thỏ cảnh" },
            new Category { Id = 4, Name = "Chuột Hamster", Description = "Các giống hamster" },
            new Category { Id = 5, Name = "Chim", Description = "Các loại chim cảnh" }
        };

        private static List<Order> _orders = new List<Order>();
        private static List<User> _users = new List<User>
        {
            new User
            {
                Id = 1,
                Username = "admin",
                Email = "admin@animalshop.com",
                PasswordHash = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("admin123"))),
                FullName = "Administrator",
                Phone = "0123456789",
                Address = "Hà Nội",
                Role = UserRole.Admin
            }
        };
        private static List<Review> _reviews = new List<Review>();
        private static int _nextAnimalId = 7;
        private static int _nextOrderId = 1;
        private static int _nextUserId = 2;
        private static int _nextReviewId = 1;

        public static List<Animal> GetAnimals() => _animals;
        public static Animal? GetAnimalById(int id) => _animals.FirstOrDefault(a => a.Id == id);
        
        public static Animal AddAnimal(Animal animal)
        {
            animal.Id = _nextAnimalId++;
            animal.CreatedDate = DateTime.Now;
            _animals.Add(animal);
            return animal;
        }

        public static bool UpdateAnimal(Animal animal)
        {
            var existing = GetAnimalById(animal.Id);
            if (existing == null) return false;

            existing.Name = animal.Name;
            existing.Species = animal.Species;
            existing.Category = animal.Category;
            existing.Price = animal.Price;
            existing.Age = animal.Age;
            existing.Description = animal.Description;
            existing.ImageUrl = animal.ImageUrl;
            existing.Stock = animal.Stock;
            existing.IsAvailable = animal.IsAvailable;
            return true;
        }

        public static bool DeleteAnimal(int id)
        {
            var animal = GetAnimalById(id);
            if (animal == null) return false;
            return _animals.Remove(animal);
        }

        public static List<Category> GetCategories() => _categories;
        
        public static List<Order> GetOrders() => _orders;
        public static Order? GetOrderById(int id) => _orders.FirstOrDefault(o => o.Id == id);
        
        public static Order AddOrder(Order order)
        {
            order.Id = _nextOrderId++;
            order.OrderDate = DateTime.Now;
            _orders.Add(order);
            
            // Update stock
            foreach (var item in order.OrderItems)
            {
                var animal = GetAnimalById(item.AnimalId);
                if (animal != null)
                {
                    animal.Stock -= item.Quantity;
                    if (animal.Stock <= 0)
                    {
                        animal.IsAvailable = false;
                    }
                }
            }
            
            return order;
        }

        public static bool UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var order = GetOrderById(orderId);
            if (order == null) return false;
            order.Status = status;
            return true;
        }

        public static List<Order> GetOrdersByUserId(int userId) => 
            _orders.Where(o => o.UserId == userId).OrderByDescending(o => o.OrderDate).ToList();

        // User methods
        public static List<User> GetUsers() => _users;
        public static User? GetUserById(int id) => _users.FirstOrDefault(u => u.Id == id);
        public static User? GetUserByUsername(string username) => 
            _users.FirstOrDefault(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
        
        public static User AddUser(User user)
        {
            user.Id = _nextUserId++;
            user.CreatedDate = DateTime.Now;
            _users.Add(user);
            return user;
        }

        public static bool UpdateUser(User user)
        {
            var existing = GetUserById(user.Id);
            if (existing == null) return false;

            existing.Email = user.Email;
            existing.FullName = user.FullName;
            existing.Phone = user.Phone;
            existing.Address = user.Address;
            return true;
        }

        // Review methods
        public static List<Review> GetReviews() => _reviews;
        public static List<Review> GetReviewsByAnimalId(int animalId) => 
            _reviews.Where(r => r.AnimalId == animalId).OrderByDescending(r => r.CreatedDate).ToList();
        
        public static Review AddReview(Review review)
        {
            review.Id = _nextReviewId++;
            review.CreatedDate = DateTime.Now;
            _reviews.Add(review);
            return review;
        }

        public static bool DeleteReview(int id)
        {
            var review = _reviews.FirstOrDefault(r => r.Id == id);
            if (review == null) return false;
            return _reviews.Remove(review);
        }

        // Statistics
        public static object GetDashboardStats()
        {
            var totalRevenue = _orders.Where(o => o.Status != OrderStatus.Cancelled).Sum(o => o.TotalAmount);
            var totalOrders = _orders.Count;
            var totalCustomers = _users.Count(u => u.Role == UserRole.Customer);
            var totalAnimals = _animals.Count;
            var lowStockAnimals = _animals.Where(a => a.Stock <= 5 && a.Stock > 0).ToList();
            var outOfStockAnimals = _animals.Where(a => a.Stock == 0).ToList();

            var recentOrders = _orders.OrderByDescending(o => o.OrderDate).Take(10).ToList();
            var topSellingAnimals = _orders
                .Where(o => o.Status != OrderStatus.Cancelled)
                .SelectMany(o => o.OrderItems)
                .GroupBy(i => i.AnimalId)
                .Select(g => new
                {
                    AnimalId = g.Key,
                    Animal = GetAnimalById(g.Key),
                    TotalSold = g.Sum(i => i.Quantity),
                    Revenue = g.Sum(i => i.Quantity * i.Price)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(5)
                .ToList();

            return new
            {
                totalRevenue,
                totalOrders,
                totalCustomers,
                totalAnimals,
                lowStockCount = lowStockAnimals.Count,
                outOfStockCount = outOfStockAnimals.Count,
                recentOrders,
                topSellingAnimals,
                lowStockAnimals,
                outOfStockAnimals
            };
        }
    }
}
