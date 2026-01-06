using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using WebApplication4.Models;
using Microsoft.AspNetCore.Authorization;


namespace WebApplication4.Controllers
{
    public class formController : Controller
    {
        private readonly WebDbContext _Db;

        public formController(WebDbContext context)
        {
            _Db = context;
        }



        [HttpPost]
        public IActionResult SaveContact(ContactMessage msg)
        {
            if (ModelState.IsValid)
            {
                _Db.ContactMessages.Add(msg);
                _Db.SaveChanges();

                TempData["Message"] = "Your message has been sent successfully!";
                return RedirectToAction("Index");
            }

            TempData["Message"] = "Something went wrong!";
            return RedirectToAction("Index");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Subscribe(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Json(new { success = false, message = "Email is required!" });
            }

            // Check if email already exists
            bool exists = _Db.Newsletters.Any(n => n.Email == email);
            if (exists)
            {
                return Json(new { success = false, message = "You are already subscribed!" });
            }

            try
            {
                var newsletter = new Newsletter
                {
                    Email = email,
                    SubscribedAt = DateTime.Now
                };

                _Db.Newsletters.Add(newsletter);
                _Db.SaveChanges();

                return Json(new { success = true, message = "Subscribed successfully!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        // ======================
        // VIEW PAGE (About, Contact etc.)
        // ======================
        public async Task<IActionResult> ViewPage(int id)
        {
            var page = await _Db.PageContents.FindAsync(id);
            if (page == null) return NotFound();
            return View(page);
        }

        // ======================
        // SUBMIT REVIEW
        // ======================
        [HttpPost]
        public async Task<IActionResult> SubmitReview(string Name, int Rating, string Message)
        {
            var review = new Review
            {
                Name = Name,
                Rating = Rating,
                Message = Message,
                CreatedAt = DateTime.Now
            };

            await _Db.Reviews.AddAsync(review);
            await _Db.SaveChangesAsync();

            TempData["ReviewSuccess"] = "Thank you! Your review has been submitted ✅";
            return RedirectToAction("ViewPage", new { id = 5 });
        }

        // ======================
        // USER REGISTER
        // ======================
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Users model)
        {
            if (ModelState.IsValid)
            {
                _Db.Users.Add(model);
                _Db.SaveChanges();

                // Set session
                HttpContext.Session.SetString("UserEmail", model.Email);

                return RedirectToAction("Index");
            }
            return View(model);
        }

        // ======================
        // USER LOGIN
        // ======================
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            // Async query for speed
            var user = await _Db.Users
                                .AsNoTracking()
                                .FirstOrDefaultAsync(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                // Set session
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserRole", string.IsNullOrEmpty(user.Role) ? "User" : user.Role);

                // Redirect based on role
                if (!string.IsNullOrEmpty(user.Role) && user.Role.ToLower() == "admin")
                    return RedirectToAction("AdminDashboard", "Admin");

                return RedirectToAction("Index", "Form"); // User home page
            }

            ViewBag.Error = "Invalid Email or Password";
            return View();
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Form");
        }



        // ======================
        // HOME / CATEGORY LIST
        // ======================


        public IActionResult Index()
        {
            var products = _Db.Products.Where(p => p.NewDeal).ToList();
            var categories = _Db.Categories.ToList();

            var vm = new NewDealViewModel
            {
                Products = products,
                Categories = categories
            };

            return View(vm);
        }


        // ======================
        // CATEGORY PRODUCTS
        // ======================
        public IActionResult Products(int id)
        {
            List<Product> products;

            if (id == 8) // Special ID for NewDeal
            {
                products = _Db.Products.Where(p => p.NewDeal).ToList();
                ViewBag.CategoryName = "NewDeal";
            }
            else
            {
                products = _Db.Products.Where(p => p.CategoryId == id).ToList();
                var category = _Db.Categories.FirstOrDefault(c => c.Id == id);
                ViewBag.CategoryName = category?.Name ?? "Category";
            }

            return View(products);
        }

        // Show single product details
        public async Task<IActionResult> ProductDetails(int id)
        {
            var product = await _Db.Products.Include(p => p.Category)
                                            .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            ViewBag.ProductColor = product.Color; // optional
            ViewBag.IsNewDeal = product.NewDeal;  // to show badge or highlight
            return View(product);
        }

      





        // ======================
        // HELPER: GET LOGGED-IN USER
        // ======================
        private Users? GetLoggedInUser()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email)) return null;

            return _Db.Users.FirstOrDefault(u => u.Email == email);
        }
        public int GetCartCount()
        {
            var user = GetLoggedInUser();
            if (user == null) return 0;
            return _Db.Carts.Where(c => c.UserId == user.Id).Sum(c => c.Quantity);
        }


        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return Json(new { success = false, message = "Please login first." });

            var user = _Db.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
                return Json(new { success = false, message = "User not found." });

            var cartItem = _Db.Carts.FirstOrDefault(c => c.ProductId == productId && c.UserId == user.Id);
            if (cartItem != null)
                cartItem.Quantity += quantity;
            else
                _Db.Carts.Add(new Cart { ProductId = productId, UserId = user.Id, Quantity = quantity });

            _Db.SaveChanges();

            int cartCount = _Db.Carts.Where(c => c.UserId == user.Id).Sum(c => c.Quantity);

            return Json(new { success = true, message = "Product added to cart!", cartCount = cartCount });
        }


        // ======================
        // BUY NOW
        // ======================
        [HttpPost]
        public async Task<IActionResult> BuyNow(int productId, int quantity = 1)
        {
            var user = GetLoggedInUser();
            if (user == null) return RedirectToAction("Register");

            var product = await _Db.Products.FindAsync(productId);
            if (product == null) return NotFound();

            var cartItem = await _Db.Carts.FirstOrDefaultAsync(c => c.UserId == user.Id && c.ProductId == productId);
            if (cartItem != null)
                cartItem.Quantity += quantity;
            else
                await _Db.Carts.AddAsync(new Cart
                {
                    UserId = user.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    AddedAt = DateTime.Now
                });

            await _Db.SaveChangesAsync();
            return RedirectToAction("Checkout");
        }

        // ======================
        // CART PAGE
        // ======================
        public async Task<IActionResult> Cart()
        {
            var user = GetLoggedInUser();
            if (user == null) return RedirectToAction("Register");

            var cartItems = await _Db.Carts.Include(c => c.Product).Where(c => c.UserId == user.Id).ToListAsync();
            return View(cartItems);
        }

        // ======================
        // UPDATE / REMOVE CART ITEMS
        // ======================
        [HttpPost]
        public async Task<IActionResult> UpdateCart(int cartId, string action, int quantity = 1)
        {
            var user = GetLoggedInUser();
            if (user == null) return RedirectToAction("Register");

            var item = await _Db.Carts.FirstOrDefaultAsync(c => c.Id == cartId && c.UserId == user.Id);
            if (item == null) return RedirectToAction("Cart");

            switch (action.ToLower())
            {
                case "increase":
                    item.Quantity++;
                    break;
                case "decrease":
                    if (item.Quantity > 1) item.Quantity--;
                    break;
                case "remove":
                    _Db.Carts.Remove(item);
                    break;
                case "update":
                    if (quantity > 0) item.Quantity = quantity;
                    break;
            }

            await _Db.SaveChangesAsync();
            return RedirectToAction("Cart");
        }


        // ======================
        // CHECKOUT PAGE
        // ======================
        public async Task<IActionResult> Checkout()
        {
            var user = GetLoggedInUser();
            if (user == null) return RedirectToAction("Register");

            var cartItems = await _Db.Carts
                                     .Include(c => c.Product)
                                     .Where(c => c.UserId == user.Id)
                                     .ToListAsync();

            // First + Last Name auto-fill
            ViewBag.UserFirstName = user.FirstName;
            ViewBag.UserLastName = user.LastName;

            ViewBag.UserEmail = user.Email;
            ViewBag.UserAddress = user.PostalAddress; // 👈 Auto-fill postal address


            return View(cartItems);
        }


        // ======================
        // PLACE ORDER
        // ======================
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string FullName, string Email, string Address, string PaymentMethod)
        {
            var user = GetLoggedInUser();
            if (user == null) return RedirectToAction("Register");

            var cartItems = await _Db.Carts.Include(c => c.Product).Where(c => c.UserId == user.Id).ToListAsync();
            if (!cartItems.Any())
            {
                TempData["Error"] = "Cart is empty!";
                return RedirectToAction("Cart");
            }

            foreach (var item in cartItems)
            {
                await _Db.Orders.AddAsync(new Order
                {
                    UserId = user.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    TotalPrice = item.Quantity * item.Product.Price,
                    OrderDate = DateTime.Now,
                    Status = "Pending"
                });
            }

            _Db.Carts.RemoveRange(cartItems);
            await _Db.SaveChangesAsync();

            return RedirectToAction("OrderSuccess");
        }

        // ======================
        // ORDER SUCCESS
        // ======================
        public IActionResult OrderSuccess()
        {
            return View();
        }




        // Search products by product name or category name
        public IActionResult Search(string query)
        {
            if (string.IsNullOrEmpty(query))
                return RedirectToAction("Index");

            // Try to find a category matching search query
            var category = _Db.Categories.FirstOrDefault(c => EF.Functions.Like(c.Name, $"%{query}%"));

            List<Product> products;

            if (category != null)
            {
                // If category matched, show all products of that category
                products = _Db.Products
                              .Where(p => p.CategoryId == category.Id)
                              .Include(p => p.Category)
                              .ToList();
                ViewBag.CategoryName = $"Category: {category.Name}";
            }
            else
            {
                // Otherwise search by product name
                products = _Db.Products
                              .Where(p => EF.Functions.Like(p.Name, $"%{query}%"))
                              .Include(p => p.Category)
                              .ToList();
                ViewBag.CategoryName = $"Search Results for '{query}'";
            }

            return View("Products", products); // Reuse Products view
        }
        // ================= PROFILE PAGE =================
        public IActionResult Profile()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToAction("Login");

            var user = _Db.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }

        [HttpPost]
        public IActionResult Profile(Users model)
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToAction("Login");

            var user = _Db.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
                return RedirectToAction("Login");

            // Update user info
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            // Only update password if not empty
            if (!string.IsNullOrEmpty(model.Password))
                user.Password = model.Password;

            _Db.SaveChanges();

            ViewBag.Message = "Profile updated successfully!";
            return View(user);
        }

        // ================= ORDERS PAGE =================
        public IActionResult Orders()
        {
            var userEmail = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(userEmail))
                return RedirectToAction("Login");

            var user = _Db.Users.FirstOrDefault(u => u.Email == userEmail);
            if (user == null)
                return RedirectToAction("Login");

            var orders = _Db.Orders
                .Where(o => o.UserId == user.Id)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            return View(orders);
        }

    }
}
