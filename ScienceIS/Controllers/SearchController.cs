using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ScienceIS.Data;
using ScienceIS.Models.ViewModels;

namespace ScienceIS.Controllers
{
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(SearchViewModel? vm)
        {
            vm ??= new SearchViewModel();
            vm.Journals = new SelectList(await _context.Journals.OrderBy(j => j.Name).ToListAsync(), "Id", "Name", vm.JournalId);

            var query = _context.Publications
                .Include(p => p.Journal)
                .Include(p => p.PublicationAuthors).ThenInclude(pa => pa.Employee)
                .AsQueryable();

            bool hasFilter = false;

            if (!string.IsNullOrWhiteSpace(vm.AuthorName))
            {
                hasFilter = true;
                var search = vm.AuthorName.ToLower();
                query = query.Where(p => p.PublicationAuthors.Any(pa =>
                    pa.Employee.LastName.ToLower().Contains(search) ||
                    pa.Employee.FirstName.ToLower().Contains(search) ||
                    (pa.Employee.MiddleName != null && pa.Employee.MiddleName.ToLower().Contains(search))));
            }

            if (!string.IsNullOrWhiteSpace(vm.Title))
            {
                hasFilter = true;
                var search = vm.Title.ToLower();
                query = query.Where(p => p.Title.ToLower().Contains(search));
            }

            if (vm.Year.HasValue)
            {
                hasFilter = true;
                query = query.Where(p => p.Year == vm.Year.Value);
            }

            if (vm.JournalId.HasValue)
            {
                hasFilter = true;
                query = query.Where(p => p.JournalId == vm.JournalId.Value);
            }

            if (hasFilter)
            {
                vm.Results = await query.OrderByDescending(p => p.Year).ThenBy(p => p.Title).ToListAsync();
                vm.Searched = true;
            }

            return View(vm);
        }
    }
}
