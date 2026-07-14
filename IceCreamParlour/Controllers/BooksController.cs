using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using IceCreamParlour.Data;
using IceCreamParlour.Models;

namespace IceCreamParlour.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _db;

        public BooksController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Order(string? title)
        {
            var books = new List<RecipeBook>
            {
                new RecipeBook { Title = "Ice-Cream Classics",       Price = 20.00m, ColorClass = "book-classics" },
                new RecipeBook { Title = "Fruitful Flavors",         Price = 18.00m, ColorClass = "book-fruitful" },
                new RecipeBook { Title = "Chocolate Delights",       Price = 22.00m, ColorClass = "book-chocolate" },
                new RecipeBook { Title = "Royal Sundaes",            Price = 25.00m, ColorClass = "book-royal" },
                new RecipeBook { Title = "Kids Special Ice-Creams",  Price = 15.00m, ColorClass = "book-kids" },
            };

            ViewBag.PreselectedTitle = title;
            return View(books);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Order(string title, int quantity)
        {
            var customerName = User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.Name) : null;
            var customerEmail = User.Identity?.IsAuthenticated == true ? User.FindFirstValue(ClaimTypes.Email) : null;

            _db.BookOrders.Add(new BookOrder
            {
                BookTitle = title,
                Quantity = quantity < 1 ? 1 : quantity,
                CustomerName = customerName,
                CustomerEmail = customerEmail,
                Status = "New",
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            TempData["OrderSuccess"] = $"{quantity} x \"{title}\" added to your order.";
            return RedirectToAction("Order");
        }
    }
}
