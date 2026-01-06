using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication4.Migrations
{
    /// <inheritdoc />
    public partial class AddNewDealCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NewDeal",
                table: "Categories",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "NewDeal",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "NewDeal",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3,
                column: "NewDeal",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4,
                column: "NewDeal",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 5,
                column: "NewDeal",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 6,
                column: "NewDeal",
                value: null);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 7,
                column: "NewDeal",
                value: null);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "BannerImageUrl", "Description", "ImageUrl", "Name", "NewDeal" },
                values: new object[] { 8, "/images/dev1.jpg", "Special NewDeal products", "/images/de1.jpg", "NewDeal", null });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Color", "Description", "ImageUrl", "Name", "NewDeal", "Price", "Stock" },
                values: new object[,]
                {
                    { 71, 8, "", "A combo plate featuring juicy grilled wings, a classic burger, and crispy fries.", "/images/de1.jpg", "Grilled Chicken Wings with Burger and Fries", true, 12.99m, 20 },
                    { 72, 8, "", "A delicious double cheeseburger served with fries and an ice-cold Coke.", "/images/de2.jpg", "Double Cheeseburger Meal with Fries and Coke", true, 10.49m, 30 },
                    { 73, 8, "", "Crispy golden chicken strips served with assorted dips and fries.", "/images/de3.jpg", "Fried Chicken Strips with Dips and Fries", true, 9.99m, 25 },
                    { 74, 8, "", "Flavorful grilled chicken skewers served with seasoned rice and fries.", "/images/de4.jpg", "Grilled Chicken Skewers with Rice and Fries", true, 13.49m, 18 },
                    { 75, 8, "", "Fun platter of nuggets, crispy fries, and mini pancake bites.", "/images/de5.jpg", "Chicken Nuggets, Fries and Mini Pancakes", true, 8.99m, 40 },
                    { 76, 8, "", "A massive platter with burgers, wings, fries, and dipping sauces.", "/images/de6.jpg", "Loaded Fast Food Platter", true, 15.99m, 10 },
                    { 77, 8, "", "Chicken burger paired with fried chicken strips and crispy fries.", "/images/de7.jpg", "Chicken Burger Meal with Fried Chicken and Fries", true, 11.99m, 22 },
                    { 78, 8, "", "Pizza slices, burgers, wings, and fries — the complete feast!", "/images/de8.jpg", "Ultimate Combo Platter", true, 18.99m, 15 },
                    { 79, 8, "", "A loaded tray with a burger, chicken, and cheesy pizza-fries.", "/images/de9.jpg", "Burger, Fried Chicken & Pizza Fries Tray", true, 14.49m, 20 },
                    { 80, 8, "", "Platter with double burgers, crunchy chicken bites, and fries.", "/images/de10.jpg", "Double Burgers with Chicken Bites and Fries", true, 13.99m, 25 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 71);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 72);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 73);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 74);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 75);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 76);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 77);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 78);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 79);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 80);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DropColumn(
                name: "NewDeal",
                table: "Categories");
        }
    }
}
