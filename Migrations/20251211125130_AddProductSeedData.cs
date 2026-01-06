using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication4.Migrations
{
    /// <inheritdoc />
    public partial class AddProductSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Color", "Description", "ImageUrl", "IsTrending", "Name", "Price", "Stock" },
                values: new object[,]
                {
                    { 1, 2, "", "Delicious juicy burger", "/images/b1.jpg", false, "Burger b1", 450m, 20 },
                    { 2, 2, "", "Cheesy grilled burger", "/images/b2.jpg", false, "Burger b2", 480m, 18 },
                    { 3, 2, "", "Double patty burger", "/images/b3.jpg", false, "Burger b3", 520m, 15 },
                    { 4, 2, "", "Crispy chicken burger", "/images/b4.jpg", false, "Burger b4", 470m, 22 },
                    { 5, 2, "", "Smoky grilled burger", "/images/b5.jpg", false, "Burger b5", 500m, 17 },
                    { 6, 2, "", "Classic beef burger", "/images/b6.jpg", false, "Burger b6", 530m, 12 },
                    { 7, 2, "", "Loaded spicy burger", "/images/b7.jpg", false, "Burger b7", 490m, 19 },
                    { 8, 2, "", "Crunchy zinger burger", "/images/b8.jpg", false, "Burger b8", 510m, 16 },
                    { 9, 2, "", "Veg deluxe burger", "/images/b9.jpg", false, "Burger b9", 430m, 25 },
                    { 10, 2, "", "Premium gourmet burger", "/images/b10.jpg", false, "Burger b10", 550m, 14 },
                    { 11, 6, "", "Refreshing drink", "/images/br1.jpg", false, "Drink br1", 180m, 30 },
                    { 12, 6, "", "Fresh fruit drink", "/images/br2.jpg", false, "Drink br2", 200m, 25 },
                    { 13, 6, "", "Cold summer beverage", "/images/br3.jpg", false, "Drink br3", 170m, 28 },
                    { 14, 6, "", "Sweet refreshing drink", "/images/br4.jpg", false, "Drink br4", 190m, 22 },
                    { 15, 6, "", "Minty cool drink", "/images/br5.jpg", false, "Drink br5", 210m, 20 },
                    { 16, 6, "", "Lemon soda", "/images/br6.jpg", false, "Drink br6", 160m, 35 },
                    { 17, 6, "", "Tasty orange drink", "/images/br7.jpg", false, "Drink br7", 175m, 24 },
                    { 18, 6, "", "Mango shake", "/images/br8.jpg", false, "Drink br8", 220m, 18 },
                    { 19, 6, "", "Strawberry drink", "/images/br9.jpg", false, "Drink br9", 230m, 16 },
                    { 20, 6, "", "Berry smoothie", "/images/br10.jpg", false, "Drink br10", 240m, 12 },
                    { 21, 3, "", "Creamy pasta", "/images/p1.jpg", false, "Pasta p1", 350m, 20 },
                    { 22, 3, "", "Cheese loaded pasta", "/images/p2.jpg", false, "Pasta p2", 380m, 18 },
                    { 23, 3, "", "White sauce pasta", "/images/p3.jpg", false, "Pasta p3", 360m, 22 },
                    { 24, 3, "", "Red sauce pasta", "/images/p4.jpg", false, "Pasta p4", 370m, 17 },
                    { 25, 3, "", "Spicy Italian pasta", "/images/p5.jpg", false, "Pasta p5", 400m, 15 },
                    { 26, 3, "", "Special creamy pasta", "/images/p6.jpg", false, "Pasta p6", 420m, 16 },
                    { 27, 3, "", "Herb infused pasta", "/images/p7.jpg", false, "Pasta p7", 390m, 19 },
                    { 28, 3, "", "Italian style pasta", "/images/p8.jpg", false, "Pasta p8", 410m, 13 },
                    { 29, 3, "", "Special red pasta", "/images/p9.jpg", false, "Pasta p9", 380m, 20 },
                    { 30, 3, "", "Golden cheese pasta", "/images/p10.jpg", false, "Pasta p10", 430m, 12 },
                    { 31, 1, "", "Cheesy delicious pizza", "/images/pi1.jpg", false, "Pizza pi1", 950m, 10 },
                    { 32, 1, "", "Spicy pepperoni pizza", "/images/pi2.jpg", false, "Pizza pi2", 1050m, 8 },
                    { 33, 1, "", "Veg loaded pizza", "/images/pi3.jpg", false, "Pizza pi3", 900m, 12 },
                    { 34, 1, "", "Chicken supreme pizza", "/images/pi4.jpg", false, "Pizza pi4", 1150m, 7 },
                    { 35, 1, "", "Classic cheese pizza", "/images/pi5.jpg", false, "Pizza pi5", 880m, 15 },
                    { 36, 1, "", "Double cheese pizza", "/images/pi6.jpg", false, "Pizza pi6", 990m, 9 },
                    { 37, 1, "", "BBQ chicken pizza", "/images/pi7.jpg", false, "Pizza pi7", 1200m, 6 },
                    { 38, 1, "", "Mushroom special pizza", "/images/pi8.jpg", false, "Pizza pi8", 930m, 11 },
                    { 39, 1, "", "Italian thin crust pizza", "/images/pi9.jpg", false, "Pizza pi9", 1100m, 8 },
                    { 40, 1, "", "Premium deluxe pizza", "/images/pi10.jpg", false, "Pizza pi10", 1300m, 5 },
                    { 41, 4, "", "Crispy golden wings served with tangy dip", "/images/w1.jpg", false, "Wings w1", 500m, 20 },
                    { 42, 4, "", "Spicy fried wings with signature seasoning", "/images/w2.jpg", false, "Wings w2", 520m, 18 },
                    { 43, 4, "", "Juicy BBQ wings coated in smoky sauce", "/images/w3.jpg", false, "Wings w3", 550m, 16 },
                    { 44, 4, "", "Crispy wings with garlic seasoning and fries", "/images/w4.jpg", false, "Wings w4", 480m, 22 },
                    { 45, 4, "", "Hot & spicy wings with crunchy fries", "/images/w5.jpg", false, "Wings w5", 590m, 15 },
                    { 46, 4, "", "Tender wings served with creamy ranch dip", "/images/w6.jpg", false, "Wings w6", 600m, 14 },
                    { 47, 4, "", "Crispy fried wings with golden french fries", "/images/w7.jpg", false, "Wings w7", 530m, 19 },
                    { 48, 4, "", "Loaded spicy wings with house special sauce", "/images/w8.jpg", false, "Wings w8", 620m, 13 },
                    { 49, 4, "", "Flavour-packed wings glazed with sweet heat sauce", "/images/w9.jpg", false, "Wings w9", 650m, 12 },
                    { 50, 4, "", "Classic crispy wings served fresh with fries", "/images/w10.jpg", false, "Wings w10", 500m, 20 },
                    { 51, 5, "", "Rich creamy sauce perfect for dipping and topping", "/images/sa1.jpg", false, "Sauce sa1", 90m, 30 },
                    { 52, 5, "", "Tangy and flavorful sauce to enhance your meals", "/images/sa2.jpg", false, "Sauce sa2", 95m, 28 },
                    { 53, 5, "", "Smooth classic sauce with a mild savory taste", "/images/sa3.jpg", false, "Sauce sa3", 100m, 25 },
                    { 54, 5, "", "Bold spicy sauce made with blended chillies", "/images/sa4.jpg", false, "Sauce sa4", 110m, 22 },
                    { 55, 5, "", "Sweet and tangy sauce ideal for wings and fries", "/images/sa5.jpg", false, "Sauce sa5", 120m, 20 },
                    { 56, 5, "", "Zesty garlic sauce with a smooth creamy finish", "/images/sa6.jpg", false, "Sauce sa6", 105m, 18 },
                    { 57, 5, "", "Fiery hot sauce for spice lovers", "/images/sa7.jpg", false, "Sauce sa7", 115m, 16 },
                    { 58, 5, "", "Smoky BBQ-inspired sauce with a rich flavor", "/images/sa8.jpg", false, "Sauce sa8", 108m, 14 },
                    { 59, 5, "", "Thick special house blend sauce with deep flavor", "/images/sa9.jpg", false, "Sauce sa9", 130m, 12 },
                    { 60, 5, "", "Creamy cheese-infused sauce perfect for dipping", "/images/sa10.jpg", false, "Sauce sa10", 140m, 10 },
                    { 61, 7, "", "Fresh toasted sandwich filled with creamy layers and veggies", "/images/s1.jpg", false, "Sandwich s1", 300m, 15 },
                    { 62, 7, "", "Crispy grilled sandwich packed with cheese and seasoning", "/images/s2.jpg", false, "Sandwich s2", 320m, 14 },
                    { 63, 7, "", "Loaded sandwich with fresh vegetables and melted cheese", "/images/s3.jpg", false, "Sandwich s3", 330m, 13 },
                    { 64, 7, "", "Golden grilled sandwich with rich savory filling", "/images/s4.jpg", false, "Sandwich s4", 340m, 12 },
                    { 65, 7, "", "Classic toasted sandwich served with fresh toppings", "/images/s5.jpg", false, "Sandwich s5", 350m, 11 },
                    { 66, 7, "", "Premium cheese-filled sandwich with a crispy outer layer", "/images/s6.jpg", false, "Sandwich s6", 360m, 10 },
                    { 67, 7, "", "Stuffed sandwich with flavorful spices and soft bread", "/images/s7.jpg", false, "Sandwich s7", 370m, 9 },
                    { 68, 7, "", "Grilled sandwich packed with fresh lettuce and cheese", "/images/s8.jpg", false, "Sandwich s8", 380m, 8 },
                    { 69, 7, "", "Crispy toasted sandwich served with a rich creamy filling", "/images/s9.jpg", false, "Sandwich s9", 390m, 7 },
                    { 70, 7, "", "Deluxe sandwich with cheese, veggies, and special sauce", "/images/s10.jpg", false, "Sandwich s10", 400m, 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 66);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 69);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 70);
        }
    }
}
