using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MotoShop.DAL.Migrations
{
    /// <inheritdoc />
    public partial class SeedCatalogItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Price",
                table: "CatalogItems");

            migrationBuilder.AddColumn<decimal>(
                name: "SuggestedPrice",
                table: "CatalogItems",
                type: "decimal(18,0)",
                precision: 18,
                scale: 0,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.InsertData(
                table: "CatalogItems",
                columns: new[] { "Id", "IsActive", "Name", "SuggestedPrice", "Type" },
                values: new object[,]
                {
                    { 1, true, "Nhớt máy", 120000m, 0 },
                    { 2, true, "Bugi", 40000m, 0 },
                    { 3, true, "Má phanh", 80000m, 0 },
                    { 4, true, "Ruột xe", 70000m, 0 },
                    { 5, true, "Bình ắc quy", 350000m, 0 },
                    { 6, true, "Công thay nhớt", 20000m, 1 },
                    { 7, true, "Công vá ruột", 30000m, 1 },
                    { 8, true, "Công bảo dưỡng", 150000m, 1 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "CatalogItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "SuggestedPrice",
                table: "CatalogItems");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "CatalogItems",
                type: "decimal(18,0)",
                precision: 18,
                nullable: false,
                defaultValue: 0m);
        }
    }
}
