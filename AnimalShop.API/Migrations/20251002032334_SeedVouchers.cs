using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnimalShop.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedVouchers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Vouchers",
                columns: new[] { "Id", "Code", "Description", "EndDate", "IsActive", "MaxUsageCount", "MinimumOrderAmount", "StartDate", "Type", "UsedCount", "Value" },
                values: new object[,]
                {
                    { 1, "WELCOME10", "Giảm 10% cho khách hàng mới - Không giới hạn đơn hàng", new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 100, 0m, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, 10m },
                    { 2, "FREESHIP", "Miễn phí ship cho đơn từ 500k", new DateTime(2025, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 0, 500000m, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, 50000m },
                    { 3, "VIP500K", "Giảm 500k cho đơn hàng từ 5 triệu", new DateTime(2025, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 50, 5000000m, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, 0, 500000m },
                    { 4, "FLASH20", "Flash Sale - Giảm 20% (Đơn từ 2tr, giới hạn 20 lượt)", new DateTime(2025, 10, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 20, 2000000m, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, 20m },
                    { 5, "NEWPET15", "Giảm 15% cho thú cưng đầu tiên (Đơn từ 1tr)", new DateTime(2026, 12, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), true, 200, 1000000m, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 0, 0, 15m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Vouchers",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
