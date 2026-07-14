using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IceCreamParlour.Data;

namespace IceCreamParlour.Controllers
{
    public class FaqController : Controller
    {
        private readonly ApplicationDbContext _db;

        public FaqController(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            var faqs = await _db.FaqEntries.OrderBy(f => f.SortOrder).ToListAsync();
            return View(faqs);
        }
    }
}
