using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication4.Models;
using System.Threading.Tasks;

namespace WebApplication4.Controllers
{
    public class AdminController : Controller
    {
        private readonly WebDbContext _Db;

        public AdminController(WebDbContext context)
        {
            _Db = context;
        }

        // =======================
        // DASHBOARD
        // =======================
        public async Task<IActionResult> AdminDashboard()
        {
            // Session se role check
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin")
                return RedirectToAction("Login", "form"); // Non-admin redirect

            var email = HttpContext.Session.GetString("UserEmail");
            string firstName = "Guest";

            if (!string.IsNullOrEmpty(email))
            {
                var user = await _Db.Users
                                    .Where(u => u.Email == email)
                                    .Select(u => new { u.FirstName })
                                    .FirstOrDefaultAsync();
                if (user != null)
                    firstName = user.FirstName;
            }

            ViewBag.Message = $"Welcome, {firstName}!";
            return View();
        }

        // =======================
        // USERS CRUD
        // =======================
        public async Task<IActionResult> Users()
        {
            return View(await _Db.Users.ToListAsync());
        }

        public async Task<IActionResult> EditUser(int? id)
        {
            if (id == null) return NotFound();
            var user = await _Db.Users.FindAsync(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // =======================
        // CATEGORIES CRUD
        // =======================
        public async Task<IActionResult> Categories()
        {
            return View(await _Db.Categories.ToListAsync());
        }

        public async Task<IActionResult> EditCategory(int? id)
        {
            if (id == null) return NotFound();
            var category = await _Db.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCategory(Category category)
        {
            if (!ModelState.IsValid) return View(category);
            _Db.Categories.Update(category);
            await _Db.SaveChangesAsync();
            return RedirectToAction(nameof(Categories));
        }

        public async Task<IActionResult> DeleteCategory(int? id)
        {
            if (id == null) return NotFound();
            var category = await _Db.Categories.FindAsync(id);
            if (category != null)
            {
                _Db.Categories.Remove(category);
                await _Db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Categories));
        }

        // =======================
        // PRODUCTS CRUD
        // =======================
        public async Task<IActionResult> Products()
        {
            var products = await _Db.Products
                                    .AsNoTracking()
                                    .Include(p => p.Category)
                                    .OrderByDescending(p => p.Id)
                                    .Take(100)
                                    .ToListAsync();
            return View(products);
        }

        public async Task<IActionResult> AddProduct()
        {
            ViewBag.Categories = await _Db.Categories.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _Db.Categories.ToListAsync();
                return View(product);
            }

            _Db.Products.Add(product);
            await _Db.SaveChangesAsync();
            TempData["Success"] = "Product added successfully!";
            return RedirectToAction(nameof(Products));
        }

        public async Task<IActionResult> EditProduct(int? id)
        {
            if (id == null) return NotFound();
            var product = await _Db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
            if (product == null) return NotFound();

            ViewBag.Categories = await _Db.Categories.ToListAsync();
            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _Db.Categories.ToListAsync();
                return View(product);
            }

            var existingProduct = await _Db.Products.FindAsync(product.Id);
            if (existingProduct == null) return NotFound();

            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.Description = product.Description;
            existingProduct.ImageUrl = product.ImageUrl;

            _Db.Products.Update(existingProduct);
            await _Db.SaveChangesAsync();

            TempData["Success"] = "Product updated successfully!";
            return RedirectToAction(nameof(Products));
        }

        public async Task<IActionResult> DeleteProduct(int? id)
        {
            if (id == null) return NotFound();
            var product = await _Db.Products.FindAsync(id);
            if (product != null)
            {
                _Db.Products.Remove(product);
                await _Db.SaveChangesAsync();
            }
            TempData["Success"] = "Product deleted successfully!";
            return RedirectToAction(nameof(Products));
        }

        // =======================
        // CARTS
        // =======================
        public async Task<IActionResult> Carts()
        {
            var carts = await _Db.Carts.Include(c => c.User)
                                       .Include(c => c.Product)
                                       .ToListAsync();
            return View(carts);
        }

        public async Task<IActionResult> DeleteCart(int? id)
        {
            if (id == null) return NotFound();
            var cart = await _Db.Carts.FindAsync(id);
            if (cart != null)
            {
                _Db.Carts.Remove(cart);
                await _Db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Carts));
        }

        // =======================
        // ORDERS
        // =======================
        public async Task<IActionResult> Orders()
        {
            var orders = await _Db.Orders
                                 .Include(o => o.User)
                                 .Include(o => o.Product)
                                 .ToListAsync();
            return View(orders);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var order = await _Db.Orders.FindAsync(id);
            if (order == null) return NotFound();

            order.Status = status;
            await _Db.SaveChangesAsync();
            return RedirectToAction(nameof(Orders));
        }

        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _Db.Orders.FindAsync(id);
            if (order != null)
            {
                _Db.Orders.Remove(order);
                await _Db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Orders));
        }

       
        // =======================
        // PAGE CONTENTS CRUD
        // =======================
        public async Task<IActionResult> PageContents()
        {
            var pages = await _Db.PageContents.ToListAsync();
            return View(pages);
        }


        public async Task<IActionResult> DeletePage(int? id)
        {
            if (id == null) return NotFound();
            var page = await _Db.PageContents.FindAsync(id);
            if (page != null)
            {
                _Db.PageContents.Remove(page);
                await _Db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(PageContents));
        }

      

        public IActionResult ContactMessages()
        {
            var messages = _Db.ContactMessages
                              .OrderByDescending(m => m.CreatedAt)
                              .ToList();
            return View(messages);
        }
    }
}

