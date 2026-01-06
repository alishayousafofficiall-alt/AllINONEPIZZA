using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication4.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoriesSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "BannerImageUrl", "Description", "ImageUrl", "Name" },
                values: new object[,]
                {
                    { 1, "/images/piz1.jpg", "Delicious pizzas with fresh ingredients", "/images/pi1.jpg", "Pizza" },
                    { 2, "/images/bu2.jpg", "Juicy burgers for every taste", "/images/bu1.jpg", "Burger" },
                    { 3, "/images/pa2.jpg", "Tasty pasta dishes with rich sauces", "/images/pa1.jpg", "Pasta" },
                    { 4, "/images/wf2.jpg", "Crispy wings with golden fries", "/images/wf1.jpg", "Wings & Fries" },
                    { 5, "/images/sau2.jpg", "Variety of delicious sauces", "/images/sau1.jpg", "Sauces" },
                    { 6, "/images/bi2.jpg", "Refreshing drinks to accompany your meal", "/images/bi1.jpg", "Beverages" },
                    { 7, "/images/san2.jpg", "Tasty sandwiches made fresh daily", "/images/san1.jpg", "Sandwich" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7);
        }
    }
}
