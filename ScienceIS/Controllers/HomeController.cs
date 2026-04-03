using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScienceIS.Data;

namespace ScienceIS.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalEmployees = await _context.Employees.CountAsync();
            ViewBag.TotalPublications = await _context.Publications.CountAsync();
            ViewBag.TotalJournals = await _context.Journals.CountAsync();
            ViewBag.RecentPublications = await _context.Publications
                .Include(p => p.Journal)
                .Include(p => p.PublicationAuthors).ThenInclude(pa => pa.Employee)
                .OrderByDescending(p => p.CreatedAt)
                .Take(5)
                .ToListAsync();
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
