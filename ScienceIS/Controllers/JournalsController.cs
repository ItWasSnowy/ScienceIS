using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ScienceIS.Data;
using ScienceIS.Models;
using ScienceIS.Models.Auth;

namespace ScienceIS.Controllers
{
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
    public class JournalsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public JournalsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var journals = await _context.Journals
                .Include(j => j.Publications)
                .OrderBy(j => j.Name)
                .ToListAsync();
            return View(journals);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Journal journal)
        {
            if (ModelState.IsValid)
            {
                _context.Add(journal);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Журнал добавлен";
                return RedirectToAction(nameof(Index));
            }
            return View(journal);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var journal = await _context.Journals.FindAsync(id);
            if (journal == null) return NotFound();
            return View(journal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Journal journal)
        {
            if (id != journal.Id) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(journal);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Журнал обновлён";
                return RedirectToAction(nameof(Index));
            }
            return View(journal);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var journal = await _context.Journals.Include(j => j.Publications).FirstOrDefaultAsync(j => j.Id == id);
            if (journal == null) return NotFound();
            return View(journal);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var journal = await _context.Journals.FindAsync(id);
            if (journal != null)
            {
                _context.Journals.Remove(journal);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Журнал удалён";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
