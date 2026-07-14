using Microsoft.AspNetCore.Mvc;
using IceCreamParlour.Data;
using IceCreamParlour.Models;

namespace IceCreamParlour.Controllers
{
    public class FeedbackController : Controller
    {
        private readonly ApplicationDbContext _db;

        public FeedbackController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new FeedbackViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FeedbackViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _db.FeedbackEntries.Add(new FeedbackEntry
            {
                FullName = model.FullName,
                Email = model.Email,
                Rating = model.Rating,
                Comments = model.Comments,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            ViewBag.Success = true;
            return View(new FeedbackViewModel());
        }
    }
}
