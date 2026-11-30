using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PizzaApi.Data.Migrations.App
{
    /// <inheritdoc />
    public partial class ExpandSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Address", "CreatedAt", "CustomerName", "CustomerPhone", "Status", "TotalPrice" },
                values: new object[,]
                {
                    { 2, "г. Москва, ул. Тверская, д. 1", new DateTime(2026, 1, 15, 13, 0, 0, 0, DateTimeKind.Utc), "Мария Иванова", "+7-900-000-00-02", "Delivering", 1690m },
                    { 3, "г. Москва, пр-т Мира, д. 20", new DateTime(2026, 1, 15, 14, 0, 0, 0, DateTimeKind.Utc), "Алексей Смирнов", "+7-900-000-00-03", "New", 869m }
                });

            migrationBuilder.InsertData(
                table: "Pizzas",
                columns: new[] { "Id", "CreatedAt", "Description", "DiameterCm", "IsAvailable", "IsVegetarian", "Name", "Price" },
                values: new object[,]
                {
                    { 8, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Соус барбекю, курица, бекон, лук", 35, true, false, "Барбекю", 690m },
                    { 9, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Курица, салат, пармезан, соус цезарь", 30, true, false, "Цезарь", 660m },
                    { 10, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Шампиньоны, моцарелла, сливочный соус", 30, true, true, "Грибная", 580m },
                    { 11, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Креветки, мидии, моцарелла, чеснок", 35, true, false, "Морская", 850m },
                    { 12, new DateTime(2026, 1, 15, 9, 0, 0, 0, DateTimeKind.Utc), "Двойная пепперони, моцарелла", 40, true, false, "Пепперони XL", 790m }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "Id", "OrderId", "PizzaId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 3, 2, 3, 2, 620m },
                    { 4, 2, 1, 1, 450m },
                    { 5, 3, 4, 1, 720m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
