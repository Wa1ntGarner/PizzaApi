using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PizzaApi.Data.Migrations.App
{
    /// <inheritdoc />
    public partial class AddPizzaDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsSpicy",
                table: "Pizzas",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "WeightGrams",
                table: "Pizzas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 520 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { true, 620 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 680 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 750 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 640 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 560 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 7,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { true, 610 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 8,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 700 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 590 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 10,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 550 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 11,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { false, 630 });

            migrationBuilder.UpdateData(
                table: "Pizzas",
                keyColumn: "Id",
                keyValue: 12,
                columns: new[] { "IsSpicy", "WeightGrams" },
                values: new object[] { true, 900 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsSpicy",
                table: "Pizzas");

            migrationBuilder.DropColumn(
                name: "WeightGrams",
                table: "Pizzas");
        }
    }
}
