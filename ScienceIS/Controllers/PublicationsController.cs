using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ScienceIS.Data;
using ScienceIS.Models;
using ScienceIS.Models.Auth;
using ScienceIS.Models.ViewModels;

namespace ScienceIS.Controllers
{
    public class PublicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PublicationsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var publications = await _context.Publications
                .Include(p => p.Journal)
                .Include(p => p.PublicationAuthors).ThenInclude(pa => pa.Employee)
                .Include(p => p.Files)
                .OrderByDescending(p => p.Year)
                .ThenByDescending(p => p.CreatedAt)
                .ToListAsync();
            return View(publications);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var pub = await _context.Publications
                .Include(p => p.Journal)
                .Include(p => p.PublicationAuthors).ThenInclude(pa => pa.Employee)
                .Include(p => p.Files)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (pub == null) return NotFound();
            return View(pub);
        }

        [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
        public async Task<IActionResult> Create()
        {
            var vm = new PublicationViewModel
            {
                Journals = new SelectList(await _context.Journals.OrderBy(j => j.Name).ToListAsync(), "Id", "Name"),
                Employees = new SelectList(await _context.Employees.OrderBy(e => e.LastName).ToListAsync(), "Id", "FullName")
            };
            vm.Publication.Year = DateTime.Now.Year;
            return View(vm);
        }

        [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PublicationViewModel vm)
        {
            ModelState.Remove("Publication.Journal");
            if (ModelState.IsValid)
            {
                _context.Publications.Add(vm.Publication);
                await _context.SaveChangesAsync();

                if (vm.SelectedAuthorIds.Any())
                {
                    int order = 1;
                    foreach (var empId in vm.SelectedAuthorIds)
                    {
                        _context.PublicationAuthors.Add(new PublicationAuthor
                        {
                            PublicationId = vm.Publication.Id,
                            EmployeeId = empId,
                            Order = order++
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                if (vm.UploadedFiles != null && vm.UploadedFiles.Any())
                {
                    await SaveFiles(vm.UploadedFiles, vm.Publication.Id);
                }

                TempData["Success"] = "Публикация успешно добавлена";
                return RedirectToAction(nameof(Index));
            }
            vm.Journals = new SelectList(await _context.Journals.OrderBy(j => j.Name).ToListAsync(), "Id", "Name", vm.Publication.JournalId);
            vm.Employees = new SelectList(await _context.Employees.OrderBy(e => e.LastName).ToListAsync(), "Id", "FullName");
            return View(vm);
        }

        [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var pub = await _context.Publications
                .Include(p => p.PublicationAuthors)
                .Include(p => p.Files)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (pub == null) return NotFound();

            var vm = new PublicationViewModel
            {
                Publication = pub,
                SelectedAuthorIds = pub.PublicationAuthors.OrderBy(pa => pa.Order).Select(pa => pa.EmployeeId).ToList(),
                Journals = new SelectList(await _context.Journals.OrderBy(j => j.Name).ToListAsync(), "Id", "Name", pub.JournalId),
                Employees = new SelectList(await _context.Employees.OrderBy(e => e.LastName).ToListAsync(), "Id", "FullName")
            };
            return View(vm);
        }

        [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PublicationViewModel vm)
        {
            if (id != vm.Publication.Id) return NotFound();
            ModelState.Remove("Publication.Journal");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vm.Publication);

                    var existingAuthors = await _context.PublicationAuthors
                        .Where(pa => pa.PublicationId == id).ToListAsync();
                    _context.PublicationAuthors.RemoveRange(existingAuthors);

                    if (vm.SelectedAuthorIds.Any())
                    {
                        int order = 1;
                        foreach (var empId in vm.SelectedAuthorIds)
                        {
                            _context.PublicationAuthors.Add(new PublicationAuthor
                            {
                                PublicationId = id,
                                EmployeeId = empId,
                                Order = order++
                            });
                        }
                    }

                    await _context.SaveChangesAsync();

                    if (vm.UploadedFiles != null && vm.UploadedFiles.Any())
                    {
                        await SaveFiles(vm.UploadedFiles, id);
                    }

                    TempData["Success"] = "Публикация обновлена";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Publications.AnyAsync(p => p.Id == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            vm.Journals = new SelectList(await _context.Journals.OrderBy(j => j.Name).ToListAsync(), "Id", "Name", vm.Publication.JournalId);
            vm.Employees = new SelectList(await _context.Employees.OrderBy(e => e.LastName).ToListAsync(), "Id", "FullName");
            return View(vm);
        }

        [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var pub = await _context.Publications
                .Include(p => p.Journal)
                .Include(p => p.PublicationAuthors).ThenInclude(pa => pa.Employee)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (pub == null) return NotFound();
            return View(pub);
        }

        [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pub = await _context.Publications.Include(p => p.Files).FirstOrDefaultAsync(p => p.Id == id);
            if (pub != null)
            {
                foreach (var file in pub.Files)
                {
                    var filePath = Path.Combine(_env.WebRootPath, "uploads", file.StoredFileName);
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
                _context.Publications.Remove(pub);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Публикация удалена";
            }
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFile(int id, int publicationId)
        {
            var file = await _context.PublicationFiles.FindAsync(id);
            if (file != null)
            {
                var filePath = Path.Combine(_env.WebRootPath, "uploads", file.StoredFileName);
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
                _context.PublicationFiles.Remove(file);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Файл удалён";
            }
            return RedirectToAction(nameof(Edit), new { id = publicationId });
        }

        [AllowAnonymous]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var file = await _context.PublicationFiles.FindAsync(id);
            if (file == null) return NotFound();
            var filePath = Path.Combine(_env.WebRootPath, "uploads", file.StoredFileName);
            if (!System.IO.File.Exists(filePath)) return NotFound();
            return PhysicalFile(filePath, file.ContentType, file.FileName);
        }

        private async Task SaveFiles(List<IFormFile> files, int publicationId)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
            Directory.CreateDirectory(uploadsDir);

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var storedName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadsDir, storedName);

                    using var stream = new FileStream(filePath, FileMode.Create);
                    await file.CopyToAsync(stream);

                    _context.PublicationFiles.Add(new PublicationFile
                    {
                        FileName = file.FileName,
                        StoredFileName = storedName,
                        ContentType = file.ContentType,
                        FileSize = file.Length,
                        PublicationId = publicationId
                    });
                }
            }
            await _context.SaveChangesAsync();
        }
    }
}
