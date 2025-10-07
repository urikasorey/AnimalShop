using Microsoft.EntityFrameworkCore;
using AnimalShop.API.Models;

namespace AnimalShop.API.Data
{
    public class AnimalShopDbContext : DbContext
    {
        public AnimalShopDbContext(DbContextOptions<AnimalShopDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Animal> Animals { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Voucher> Vouchers { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<UserPoints> UserPoints { get; set; }
        public DbSet<PointTransaction> PointTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Order>()
                .HasMany(o => o.OrderItems)
                .WithOne()
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne<Animal>()
                .WithMany()
                .HasForeignKey(r => r.AnimalId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Review>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Wishlist relationships
            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Wishlist>()
                .HasOne(w => w.Animal)
                .WithMany()
                .HasForeignKey(w => w.AnimalId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure UserPoints relationships
            modelBuilder.Entity<UserPoints>()
                .HasOne(up => up.User)
                .WithMany()
                .HasForeignKey(up => up.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Seed Categories
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Chó", Description = "Các giống chó cảnh" },
                new Category { Id = 2, Name = "Mèo", Description = "Các giống mèo cảnh" },
                new Category { Id = 3, Name = "Thỏ", Description = "Các giống thỏ cảnh" },
                new Category { Id = 4, Name = "Chuột Hamster", Description = "Các giống hamster" },
                new Category { Id = 5, Name = "Chim", Description = "Các loại chim cảnh" }
            );

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Email = "admin@animalshop.com",
                    PasswordHash = Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes("admin123"))),
                    FullName = "Administrator",
                    Phone = "0123456789",
                    Address = "Hà Nội",
                    Role = UserRole.Admin,
                    CreatedDate = new DateTime(2025, 1, 1),
                    IsActive = true
                }
            );

            // Seed Animals
            var seedDate = new DateTime(2025, 1, 1);
            modelBuilder.Entity<Animal>().HasData(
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
                    IsAvailable = true,
                    CreatedDate = seedDate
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
                    IsAvailable = true,
                    CreatedDate = seedDate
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
                    IsAvailable = true,
                    CreatedDate = seedDate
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
                    IsAvailable = true,
                    CreatedDate = seedDate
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
                    IsAvailable = true,
                    CreatedDate = seedDate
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
                    IsAvailable = true,
                    CreatedDate = seedDate
                }
            );

            // Seed Vouchers
            modelBuilder.Entity<Voucher>().HasData(
                new Voucher
                {
                    Id = 1,
                    Code = "WELCOME10",
                    Type = DiscountType.Percentage,
                    Value = 10,
                    MinimumOrderAmount = 0,
                    MaxUsageCount = 100,
                    UsedCount = 0,
                    StartDate = new DateTime(2025, 10, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    IsActive = true,
                    Description = "Giảm 10% cho khách hàng mới - Không giới hạn đơn hàng"
                },
                new Voucher
                {
                    Id = 2,
                    Code = "FREESHIP",
                    Type = DiscountType.FixedAmount,
                    Value = 50000,
                    MinimumOrderAmount = 500000,
                    MaxUsageCount = 0, // Unlimited
                    UsedCount = 0,
                    StartDate = new DateTime(2025, 10, 1),
                    EndDate = new DateTime(2025, 12, 31),
                    IsActive = true,
                    Description = "Miễn phí ship cho đơn từ 500k"
                },
                new Voucher
                {
                    Id = 3,
                    Code = "VIP500K",
                    Type = DiscountType.FixedAmount,
                    Value = 500000,
                    MinimumOrderAmount = 5000000,
                    MaxUsageCount = 50,
                    UsedCount = 0,
                    StartDate = new DateTime(2025, 10, 1),
                    EndDate = new DateTime(2025, 11, 30),
                    IsActive = true,
                    Description = "Giảm 500k cho đơn hàng từ 5 triệu"
                },
                new Voucher
                {
                    Id = 4,
                    Code = "FLASH20",
                    Type = DiscountType.Percentage,
                    Value = 20,
                    MinimumOrderAmount = 2000000,
                    MaxUsageCount = 20,
                    UsedCount = 0,
                    StartDate = new DateTime(2025, 10, 1),
                    EndDate = new DateTime(2025, 10, 7),
                    IsActive = true,
                    Description = "Flash Sale - Giảm 20% (Đơn từ 2tr, giới hạn 20 lượt)"
                },
                new Voucher
                {
                    Id = 5,
                    Code = "NEWPET15",
                    Type = DiscountType.Percentage,
                    Value = 15,
                    MinimumOrderAmount = 1000000,
                    MaxUsageCount = 200,
                    UsedCount = 0,
                    StartDate = new DateTime(2025, 10, 1),
                    EndDate = new DateTime(2026, 12, 31),
                    IsActive = true,
                    Description = "Giảm 15% cho thú cưng đầu tiên (Đơn từ 1tr)"
                }
            );
        }
    }
}
