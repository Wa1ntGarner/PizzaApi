using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PizzaApi.Data.Migrations.App
{
    /// <inheritdoc />
    public partial class AddContent : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CustomName",
                table: "OrderItems",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IngredientsSummary",
                table: "OrderItems",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: false),
                    Emoji = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    IsAvailable = table.Column<bool>(type: "bit", nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Promotions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Badge = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    DiscountPercent = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Promotions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Phone = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    WorkingHours = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    DeliveryInfo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Instagram = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteSettings", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Category", "Emoji", "IsAvailable", "Name", "Price", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Сыры", "🧀", true, "Моцарелла", 60m, 1 },
                    { 2, "Сыры", "🧀", true, "Пармезан", 80m, 2 },
                    { 3, "Мясо", "🍕", true, "Пепперони", 90m, 3 },
                    { 4, "Мясо", "🥓", true, "Ветчина", 70m, 4 },
                    { 5, "Мясо", "🥓", true, "Бекон", 80m, 5 },
                    { 6, "Мясо", "🍗", true, "Курица", 75m, 6 },
                    { 7, "Овощи", "🍄", true, "Грибы", 50m, 7 },
                    { 8, "Овощи", "🫒", true, "Оливки", 45m, 8 },
                    { 9, "Овощи", "🫑", true, "Болгарский перец", 40m, 9 },
                    { 10, "Овощи", "🌶", true, "Халапеньо", 45m, 10 },
                    { 11, "Овощи", "🍍", true, "Ананас", 55m, 11 },
                    { 12, "Овощи", "🍅", true, "Томаты", 35m, 12 }
                });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CustomName", "IngredientsSummary" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CustomName", "IngredientsSummary" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CustomName", "IngredientsSummary" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CustomName", "IngredientsSummary" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "OrderItems",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CustomName", "IngredientsSummary" },
                values: new object[] { null, null });

            migrationBuilder.InsertData(
                table: "Promotions",
                columns: new[] { "Id", "Badge", "Description", "DiscountPercent", "EndsAt", "ImageUrl", "IsActive", "SortOrder", "Title" },
                values: new object[,]
                {
                    { 1, "Выгодно", "Закажите две пиццы и получите скидку 20 % на вторую. Скидка действует ежедневно до закрытия.", 20, null, null, true, 1, "−20 % на вторую пиццу" },
                    { 2, "Доставка", "Соберите заказ от 1000 ₽ — привезём бесплатно в пределах города.", 0, null, null, true, 2, "Бесплатная доставка от 1000 ₽" }
                });

            migrationBuilder.InsertData(
                table: "SiteSettings",
                columns: new[] { "Id", "Address", "DeliveryInfo", "Email", "Instagram", "Phone", "WorkingHours" },
                values: new object[] { 1, "Москва, ул. Пиццевая, 12", "Доставка 149 ₽, бесплатно от 1000 ₽", "hello@pizzadash.ru", "@pizzadash", "+7 (495) 123-45-67", "Ежедневно с 10:00 до 23:00" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Promotions");

            migrationBuilder.DropTable(
                name: "SiteSettings");

            migrationBuilder.DropColumn(
                name: "CustomName",
                table: "OrderItems");

            migrationBuilder.DropColumn(
                name: "IngredientsSummary",
                table: "OrderItems");
        }
    }
}
