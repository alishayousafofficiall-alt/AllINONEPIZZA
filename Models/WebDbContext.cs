using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using WebApplication4.Migrations;
using static System.Collections.Specialized.BitVector32;

namespace WebApplication4.Models
{
    public class WebDbContext : DbContext
    {
        public WebDbContext(DbContextOptions<WebDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;

        public DbSet<Users> Users { get; set; } = null!;
        public DbSet<Cart> Carts { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;

        public DbSet<ContactMessage> ContactMessages { get; set; }

        public DbSet<Review> Reviews { get; set; }
        public DbSet<Newsletter> Newsletters { get; set; }

        public DbSet<PageContent> PageContents { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Pizza", ImageUrl = "/images/pi1.jpg", BannerImageUrl = "/images/piz1.jpg", Description = "Delicious pizzas with fresh ingredients" },
                new Category { Id = 2, Name = "Burger", ImageUrl = "/images/b1.jpg", BannerImageUrl = "/images/bu2.jpg", Description = "Juicy burgers for every taste" },
                new Category { Id = 3, Name = "Pasta", ImageUrl = "/images/p1.jpg", BannerImageUrl = "/images/pa2.jpg", Description = "Tasty pasta dishes with rich sauces" },
                new Category { Id = 4, Name = "Wings & Fries", ImageUrl = "/images/w1.jpg", BannerImageUrl = "/images/wf2.jpg", Description = "Crispy wings with golden fries" },
                new Category { Id = 5, Name = "Sauces", ImageUrl = "/images/s1.jpg", BannerImageUrl = "/images/sau2.jpg", Description = "Variety of delicious sauces" },
                new Category { Id = 6, Name = "Beverages", ImageUrl = "/images/br1.jpg", BannerImageUrl = "/images/bi2.jpg", Description = "Refreshing drinks to accompany your meal" },
                new Category { Id = 7, Name = "Sandwich", ImageUrl = "/images/sa1.jpg", BannerImageUrl = "/images/san2.jpg", Description = "Tasty sandwiches made fresh daily" },
                new Category { Id = 8, Name = "NewDeal", ImageUrl = "/images/de1.jpg", BannerImageUrl = "/images/dev1.jpg", Description = "Special NewDeal products" } // ✅ NewDeal category
                );

            modelBuilder.Entity<Product>().HasData(

                // Pizza
                new Product { Id = 31, Name = "Pizza pi1", Description = "Cheesy delicious pizza", Price = 950, Stock = 10, CategoryId = 1, ImageUrl = "/images/pi1.jpg" },
                new Product { Id = 32, Name = "Pizza pi2", Description = "Spicy pepperoni pizza", Price = 1050, Stock = 8, CategoryId = 1, ImageUrl = "/images/pi2.jpg" },
                new Product { Id = 33, Name = "Pizza pi3", Description = "Veg loaded pizza", Price = 900, Stock = 12, CategoryId = 1, ImageUrl = "/images/pi3.jpg" },
                new Product { Id = 34, Name = "Pizza pi4", Description = "Chicken supreme pizza", Price = 1150, Stock = 7, CategoryId = 1, ImageUrl = "/images/pi4.jpg" },
                new Product { Id = 35, Name = "Pizza pi5", Description = "Classic cheese pizza", Price = 880, Stock = 15, CategoryId = 1, ImageUrl = "/images/pi5.jpg" },
                new Product { Id = 36, Name = "Pizza pi6", Description = "Double cheese pizza", Price = 990, Stock = 9, CategoryId = 1, ImageUrl = "/images/pi6.jpg" },
                new Product { Id = 37, Name = "Pizza pi7", Description = "BBQ chicken pizza", Price = 1200, Stock = 6, CategoryId = 1, ImageUrl = "/images/pi7.jpg" },
                new Product { Id = 38, Name = "Pizza pi8", Description = "Mushroom special pizza", Price = 930, Stock = 11, CategoryId = 1, ImageUrl = "/images/pi8.jpg" },
                new Product { Id = 39, Name = "Pizza pi9", Description = "Italian thin crust pizza", Price = 1100, Stock = 8, CategoryId = 1, ImageUrl = "/images/pi9.jpg" },
                new Product { Id = 40, Name = "Pizza pi10", Description = "Premium deluxe pizza", Price = 1300, Stock = 5, CategoryId = 1, ImageUrl = "/images/pi10.jpg" },

                // Burgers
                new Product { Id = 1, Name = "Burger b1", Description = "Delicious juicy burger", Price = 450, Stock = 20, CategoryId = 2, ImageUrl = "/images/b1.jpg" },
                new Product { Id = 2, Name = "Burger b2", Description = "Cheesy grilled burger", Price = 480, Stock = 18, CategoryId = 2, ImageUrl = "/images/b2.jpg" },
                new Product { Id = 3, Name = "Burger b3", Description = "Double patty burger", Price = 520, Stock = 15, CategoryId = 2, ImageUrl = "/images/b3.jpg" },
                new Product { Id = 4, Name = "Burger b4", Description = "Crispy chicken burger", Price = 470, Stock = 22, CategoryId = 2, ImageUrl = "/images/b4.jpg" },
                new Product { Id = 5, Name = "Burger b5", Description = "Smoky grilled burger", Price = 500, Stock = 17, CategoryId = 2, ImageUrl = "/images/b5.jpg" },
                new Product { Id = 6, Name = "Burger b6", Description = "Classic beef burger", Price = 530, Stock = 12, CategoryId = 2, ImageUrl = "/images/b6.jpg" },
                new Product { Id = 7, Name = "Burger b7", Description = "Loaded spicy burger", Price = 490, Stock = 19, CategoryId = 2, ImageUrl = "/images/b7.jpg" },
                new Product { Id = 8, Name = "Burger b8", Description = "Crunchy zinger burger", Price = 510, Stock = 16, CategoryId = 2, ImageUrl = "/images/b8.jpg" },
                new Product { Id = 9, Name = "Burger b9", Description = "Veg deluxe burger", Price = 430, Stock = 25, CategoryId = 2, ImageUrl = "/images/b9.jpg" },
                new Product { Id = 10, Name = "Burger b10", Description = "Premium gourmet burger", Price = 550, Stock = 14, CategoryId = 2, ImageUrl = "/images/b10.jpg" },

                // Pasta
                new Product { Id = 21, Name = "Pasta p1", Description = "Creamy pasta", Price = 350, Stock = 20, CategoryId = 3, ImageUrl = "/images/p1.jpg" },
                new Product { Id = 22, Name = "Pasta p2", Description = "Cheese loaded pasta", Price = 380, Stock = 18, CategoryId = 3, ImageUrl = "/images/p2.jpg" },
                new Product { Id = 23, Name = "Pasta p3", Description = "White sauce pasta", Price = 360, Stock = 22, CategoryId = 3, ImageUrl = "/images/p3.jpg" },
                new Product { Id = 24, Name = "Pasta p4", Description = "Red sauce pasta", Price = 370, Stock = 17, CategoryId = 3, ImageUrl = "/images/p4.jpg" },
                new Product { Id = 25, Name = "Pasta p5", Description = "Spicy Italian pasta", Price = 400, Stock = 15, CategoryId = 3, ImageUrl = "/images/p5.jpg" },
                new Product { Id = 26, Name = "Pasta p6", Description = "Special creamy pasta", Price = 420, Stock = 16, CategoryId = 3, ImageUrl = "/images/p6.jpg" },
                new Product { Id = 27, Name = "Pasta p7", Description = "Herb infused pasta", Price = 390, Stock = 19, CategoryId = 3, ImageUrl = "/images/p7.jpg" },
                new Product { Id = 28, Name = "Pasta p8", Description = "Italian style pasta", Price = 410, Stock = 13, CategoryId = 3, ImageUrl = "/images/p8.jpg" },
                new Product { Id = 29, Name = "Pasta p9", Description = "Special red pasta", Price = 380, Stock = 20, CategoryId = 3, ImageUrl = "/images/p9.jpg" },
                new Product { Id = 30, Name = "Pasta p10", Description = "Golden cheese pasta", Price = 430, Stock = 12, CategoryId = 3, ImageUrl = "/images/p10.jpg" },

                // Wings & Fries
                new Product { Id = 41, Name = "Wings w1", Description = "Crispy golden wings served with tangy dip", Price = 500, Stock = 20, CategoryId = 4, ImageUrl = "/images/w1.jpg" },
                new Product { Id = 42, Name = "Wings w2", Description = "Spicy fried wings with signature seasoning", Price = 520, Stock = 18, CategoryId = 4, ImageUrl = "/images/w2.jpg" },
                new Product { Id = 43, Name = "Wings w3", Description = "Juicy BBQ wings coated in smoky sauce", Price = 550, Stock = 16, CategoryId = 4, ImageUrl = "/images/w3.jpg" },
                new Product { Id = 44, Name = "Wings w4", Description = "Crispy wings with garlic seasoning and fries", Price = 480, Stock = 22, CategoryId = 4, ImageUrl = "/images/w4.jpg" },
                new Product { Id = 45, Name = "Wings w5", Description = "Hot & spicy wings with crunchy fries", Price = 590, Stock = 15, CategoryId = 4, ImageUrl = "/images/w5.jpg" },
                new Product { Id = 46, Name = "Wings w6", Description = "Tender wings served with creamy ranch dip", Price = 600, Stock = 14, CategoryId = 4, ImageUrl = "/images/w6.jpg" },
                new Product { Id = 47, Name = "Wings w7", Description = "Crispy fried wings with golden french fries", Price = 530, Stock = 19, CategoryId = 4, ImageUrl = "/images/w7.jpg" },
                new Product { Id = 48, Name = "Wings w8", Description = "Loaded spicy wings with house special sauce", Price = 620, Stock = 13, CategoryId = 4, ImageUrl = "/images/w8.jpg" },
                new Product { Id = 49, Name = "Wings w9", Description = "Flavour-packed wings glazed with sweet heat sauce", Price = 650, Stock = 12, CategoryId = 4, ImageUrl = "/images/w9.jpg" },
                new Product { Id = 50, Name = "Wings w10", Description = "Classic crispy wings served fresh with fries", Price = 500, Stock = 20, CategoryId = 4, ImageUrl = "/images/w10.jpg" },

                // Sauces
                new Product { Id = 51, Name = "Sauce s1", Description = "Rich creamy sauce perfect for dipping and topping", Price = 90, Stock = 30, CategoryId = 5, ImageUrl = "/images/s1.jpg" },
                new Product { Id = 52, Name = "Sauce s2", Description = "Tangy and flavorful sauce to enhance your meals", Price = 95, Stock = 28, CategoryId = 5, ImageUrl = "/images/s2.jpg" },
                new Product { Id = 53, Name = "Sauce s3", Description = "Smooth classic sauce with a mild savory taste", Price = 100, Stock = 25, CategoryId = 5, ImageUrl = "/images/s3.jpg" },
                new Product { Id = 54, Name = "Sauce s4", Description = "Bold spicy sauce made with blended chillies", Price = 110, Stock = 22, CategoryId = 5, ImageUrl = "/images/s4.jpg" },
                new Product { Id = 55, Name = "Sauce s5", Description = "Sweet and tangy sauce ideal for wings and fries", Price = 120, Stock = 20, CategoryId = 5, ImageUrl = "/images/s5.jpg" },
                new Product { Id = 56, Name = "Sauce s6", Description = "Zesty garlic sauce with a smooth creamy finish", Price = 105, Stock = 18, CategoryId = 5, ImageUrl = "/images/s6.jpg" },
                new Product { Id = 57, Name = "Sauce s7", Description = "Fiery hot sauce for spice lovers", Price = 115, Stock = 16, CategoryId = 5, ImageUrl = "/images/s7.jpg" },
                new Product { Id = 58, Name = "Sauce s8", Description = "Smoky BBQ-inspired sauce with a rich flavor", Price = 108, Stock = 14, CategoryId = 5, ImageUrl = "/images/s8.jpg" },
                new Product { Id = 59, Name = "Sauce s9", Description = "Thick special house blend sauce with deep flavor", Price = 130, Stock = 12, CategoryId = 5, ImageUrl = "/images/s9.jpg" },
                new Product { Id = 60, Name = "Sauce s10", Description = "Creamy cheese-infused sauce perfect for dipping", Price = 140, Stock = 10, CategoryId = 5, ImageUrl = "/images/s10.jpg" },

                // Beverages
                new Product { Id = 11, Name = "Drink br1", Description = "Refreshing drink", Price = 180, Stock = 30, CategoryId = 6, ImageUrl = "/images/br1.jpg" },
                new Product { Id = 12, Name = "Drink br2", Description = "Fresh fruit drink", Price = 200, Stock = 25, CategoryId = 6, ImageUrl = "/images/br2.jpg" },
                new Product { Id = 13, Name = "Drink br3", Description = "Cold summer beverage", Price = 170, Stock = 28, CategoryId = 6, ImageUrl = "/images/br3.jpg" },
                new Product { Id = 14, Name = "Drink br4", Description = "Sweet refreshing drink", Price = 190, Stock = 22, CategoryId = 6, ImageUrl = "/images/br4.jpg" },
                new Product { Id = 15, Name = "Drink br5", Description = "Minty cool drink", Price = 210, Stock = 20, CategoryId = 6, ImageUrl = "/images/br5.jpg" },
                new Product { Id = 16, Name = "Drink br6", Description = "Lemon soda", Price = 160, Stock = 35, CategoryId = 6, ImageUrl = "/images/br6.jpg" },
                new Product { Id = 17, Name = "Drink br7", Description = "Tasty orange drink", Price = 175, Stock = 24, CategoryId = 6, ImageUrl = "/images/br7.jpg" },
                new Product { Id = 18, Name = "Drink br8", Description = "Mango shake", Price = 220, Stock = 18, CategoryId = 6, ImageUrl = "/images/br8.jpg" },
                new Product { Id = 19, Name = "Drink br9", Description = "Strawberry drink", Price = 230, Stock = 16, CategoryId = 6, ImageUrl = "/images/br9.jpg" },
                new Product { Id = 20, Name = "Drink br10", Description = "Berry smoothie", Price = 240, Stock = 12, CategoryId = 6, ImageUrl = "/images/br10.jpg" },

                // Sandwich
                new Product { Id = 61, Name = "Sandwich sa1", Description = "Fresh toasted sandwich filled with creamy layers and veggies", Price = 300, Stock = 15, CategoryId = 7, ImageUrl = "/images/sa1.jpg" },
                new Product { Id = 62, Name = "Sandwich sa2", Description = "Crispy grilled sandwich packed with cheese and seasoning", Price = 320, Stock = 14, CategoryId = 7, ImageUrl = "/images/sa2.jpg" },
                new Product { Id = 63, Name = "Sandwich sa3", Description = "Loaded sandwich with fresh vegetables and melted cheese", Price = 330, Stock = 13, CategoryId = 7, ImageUrl = "/images/sa3.jpg" },
                new Product { Id = 64, Name = "Sandwich sa4", Description = "Golden grilled sandwich with rich savory filling", Price = 340, Stock = 12, CategoryId = 7, ImageUrl = "/images/sa4.jpg" },
                new Product { Id = 65, Name = "Sandwich sa5", Description = "Classic toasted sandwich served with fresh toppings", Price = 350, Stock = 11, CategoryId = 7, ImageUrl = "/images/sa5.jpg" },
                new Product { Id = 66, Name = "Sandwich sa6", Description = "Premium cheese-filled sandwich with a crispy outer layer", Price = 360, Stock = 10, CategoryId = 7, ImageUrl = "/images/sa6.jpg" },
                new Product { Id = 67, Name = "Sandwich sa7", Description = "Stuffed sandwich with flavorful spices and soft bread", Price = 370, Stock = 9, CategoryId = 7, ImageUrl = "/images/sa7.jpg" },
                new Product { Id = 68, Name = "Sandwich sa8", Description = "Grilled sandwich packed with fresh lettuce and cheese", Price = 380, Stock = 8, CategoryId = 7, ImageUrl = "/images/sa8.jpg" },
                new Product { Id = 69, Name = "Sandwich sa9", Description = "Crispy toasted sandwich served with a rich creamy filling", Price = 390, Stock = 7, CategoryId = 7, ImageUrl = "/images/sa9.jpg" },
                new Product { Id = 70, Name = "Sandwich sa10", Description = "Deluxe sandwich with cheese, veggies, and special sauce", Price = 400, Stock = 6, CategoryId = 7, ImageUrl = "/images/sa10.jpg" },


                 new Product { Id = 71, Name = "Grilled Chicken Wings with Burger and Fries", Description = "A combo plate featuring juicy grilled wings, a classic burger, and crispy fries.", Price = 12.99m, Stock = 20, ImageUrl = "/images/de1.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 72, Name = "Double Cheeseburger Meal with Fries and Coke", Description = "A delicious double cheeseburger served with fries and an ice-cold Coke.", Price = 10.49m, Stock = 30, ImageUrl = "/images/de2.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 73, Name = "Fried Chicken Strips with Dips and Fries", Description = "Crispy golden chicken strips served with assorted dips and fries.", Price = 9.99m, Stock = 25, ImageUrl = "/images/de3.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 74, Name = "Grilled Chicken Skewers with Rice and Fries", Description = "Flavorful grilled chicken skewers served with seasoned rice and fries.", Price = 13.49m, Stock = 18, ImageUrl = "/images/de4.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 75, Name = "Chicken Nuggets, Fries and Mini Pancakes", Description = "Fun platter of nuggets, crispy fries, and mini pancake bites.", Price = 8.99m, Stock = 40, ImageUrl = "/images/de5.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 76, Name = "Loaded Fast Food Platter", Description = "A massive platter with burgers, wings, fries, and dipping sauces.", Price = 15.99m, Stock = 10, ImageUrl = "/images/de6.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 77, Name = "Chicken Burger Meal with Fried Chicken and Fries", Description = "Chicken burger paired with fried chicken strips and crispy fries.", Price = 11.99m, Stock = 22, ImageUrl = "/images/de7.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 78, Name = "Ultimate Combo Platter", Description = "Pizza slices, burgers, wings, and fries — the complete feast!", Price = 18.99m, Stock = 15, ImageUrl = "/images/de8.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 79, Name = "Burger, Fried Chicken & Pizza Fries Tray", Description = "A loaded tray with a burger, chicken, and cheesy pizza-fries.", Price = 14.49m, Stock = 20, ImageUrl = "/images/de9.jpg", NewDeal = true, CategoryId = 8 },
    new Product { Id = 80, Name = "Double Burgers with Chicken Bites and Fries", Description = "Platter with double burgers, crunchy chicken bites, and fries.", Price = 13.99m, Stock = 25, ImageUrl = "/images/de10.jpg", NewDeal = true, CategoryId = 8 }
);

            modelBuilder.Entity<PageContent>().HasData(
    new PageContent
    {
        Id = 1,
        PageName = "About",
        Title = "About us",
        Content = @"Welcome to our website! We are a dedicated team committed to providing the highest quality products to our customers. 
          Our mission is to combine excellent service with affordable prices, ensuring every customer has a 
          seamless shopping experience. We believe in transparency, trust, and building long-lasting relationships 
          with our clients. From product selection to delivery, we ensure every step meets the highest standards.",
        ImageUrl = "/images/ab1.jpg",

    },
    new PageContent
    {
        Id = 2,
        PageName = "Contact",
        Title = "Contact Us",
        Content = @"Have questions or need assistance? Our customer support team is here to help. 
          You can reach us via email at support@example.com or call us at (123) 456-7890. 
          Our office hours are Monday to Friday, 9 AM to 6 PM. We also provide live chat support for 
          instant assistance during business hours. Your feedback is important to us and helps us improve.",
        ImageUrl = "/images/co.jpg"
    },
    new PageContent
    {
        Id = 3,
        PageName = "Privacy Policy",
        Title = "Privacy Policy",
        Content = @"We value your privacy and are committed to protecting your personal information. 
          Any data you provide is securely stored and used only for order processing and customer support. 
          We do not sell, trade, or share your information with third parties without your consent. 
          Our website uses cookies to enhance your browsing experience, and you can manage your preferences at any time.",
        ImageUrl = "/images/pi.jpg"
    },
      new PageContent
      {
          Id = 4,
          PageName = "Delivery",
          Title = "Delivery Information",
          Content = @"We provide fast and reliable delivery services across the country. Orders are typically processed within 
          24 hours and delivered within 3-7 business days, depending on your location. Free shipping is available 
          for orders over $50. You can track your order at any time using our tracking system. 
          In case of delays, our support team will notify you promptly.",
          ImageUrl = "/images/de.jpg"
      },
    new PageContent
    {
        Id = 5,
        PageName = "Reviews",
        Title = "Customer Reviews",
        Content = @"Our customers are our top priority, and their feedback matters most. 
          Read honest reviews from people who have purchased our products. 
          We encourage you to leave your own review after your purchase. 
          Your experiences help us maintain quality standards and continuously improve our products and services.",
        ImageUrl = "/images/rev.jpg"
    },
    new PageContent
    {
        Id = 6,
        PageName = "Terms",
        Title = "Terms & Conditions",
        Content = @"By using our website, you agree to comply with our terms and conditions. 
          All products are subject to availability. Prices and specifications may change without notice. 
          We reserve the right to refuse service or cancel orders at our discretion. 
          For detailed terms regarding payment, delivery, and warranties, please read this section carefully.",
        ImageUrl = "/images/terms.jpg"
    },
    new PageContent
    {
        Id = 7,
        PageName = "ReturnExchange",
        Title = "Return & Exchange Policy",
        Content = @"Your satisfaction is our priority. You can return or exchange furniture items within 14 days of delivery 
          if they are in their original condition and packaging. Damaged or custom-made items may have different return terms. 
          To initiate a return or exchange, contact our support team with your order details.",
        ImageUrl = "/images/re.jpg"
    },
    new PageContent
    {
        Id = 8,
        PageName = "Services",
        Title = "Our Services",
        Content = @"We offer a range of services to enhance your furniture shopping experience:
          - Free delivery on orders above $50
          - Professional assembly service for all furniture
          - Customized furniture design consultation
          - Warranty and after-sales support
          Our goal is to make your furniture purchase easy, convenient, and stress-free.",
        ImageUrl = "/images/su.jpg"
    }
); 

        }
    }
}
