using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ScienceIS.Data;
using ScienceIS.Models;
using ScienceIS.Models.Auth;
using ScienceIS.Models.ViewModels;
using ScienceIS.Services;

namespace ScienceIS.Controllers
{
    [Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ExcelExportService _excelExportService;

        public ReportsController(ApplicationDbContext context, ExcelExportService excelExportService)
        {
            _context = context;
            _excelExportService = excelExportService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Employees = new SelectList(
                await _context.Employees.OrderBy(e => e.LastName).ToListAsync(), "Id", "FullName");

            var years = await _context.Publications.Select(p => p.Year).Distinct().OrderByDescending(y => y).ToListAsync();
            ViewBag.Years = years;

            return View();
        }

        public async Task<IActionResult> ByEmployee(int employeeId)
        {
            var vm = await BuildEmployeeReportAsync(employeeId);
            if (vm == null) return NotFound();
            return View(vm);
        }

        public async Task<IActionResult> ByYear(int year)
        {
            var vm = await BuildYearReportAsync(year);
            return View(vm);
        }

        public async Task<IActionResult> Statistics()
        {
            var vm = await BuildStatisticsAsync();
            return View(vm);
        }

        public async Task<IActionResult> ExportByEmployee(int employeeId)
        {
            var vm = await BuildEmployeeReportAsync(employeeId);
            if (vm == null) return NotFound();

            var bytes = _excelExportService.ExportEmployeeReport(vm);
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"report_employee_{employeeId}_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        public async Task<IActionResult> ExportByYear(int year)
        {
            var vm = await BuildYearReportAsync(year);
            var bytes = _excelExportService.ExportYearReport(vm);
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"report_year_{year}_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        public async Task<IActionResult> ExportStatistics()
        {
            var vm = await BuildStatisticsAsync();
            var bytes = _excelExportService.ExportStatistics(vm);
            return File(
                bytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"report_statistics_{DateTime.Now:yyyyMMddHHmmss}.xlsx");
        }

        private async Task<EmployeeReportViewModel?> BuildEmployeeReportAsync(int employeeId)
        {
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null) return null;

            var publications = await _context.Publications
                .Include(p => p.Journal)
                .Include(p => p.PublicationAuthors).ThenInclude(pa => pa.Employee)
                .Where(p => p.PublicationAuthors.Any(pa => pa.EmployeeId == employeeId))
                .OrderByDescending(p => p.Year)
                .ThenBy(p => p.Title)
                .ToListAsync();

            return new EmployeeReportViewModel
            {
                Employee = employee,
                Publications = publications
            };
        }

        private async Task<YearReportViewModel> BuildYearReportAsync(int year)
        {
            var publications = await _context.Publications
                .Include(p => p.Journal)
                .Include(p => p.PublicationAuthors).ThenInclude(pa => pa.Employee)
                .Where(p => p.Year == year)
                .OrderBy(p => p.Title)
                .ToListAsync();

            return new YearReportViewModel
            {
                Year = year,
                Count = publications.Count,
                Publications = publications
            };
        }

        private async Task<StatisticsViewModel> BuildStatisticsAsync()
        {
            var totalPublications = await _context.Publications.CountAsync();
            var totalEmployees = await _context.Employees.CountAsync();
            var totalJournals = await _context.Journals.CountAsync();

            var vm = new StatisticsViewModel
            {
                TotalPublications = totalPublications,
                TotalEmployees = totalEmployees,
                TotalJournals = totalJournals,
                AvgPublicationsPerEmployee = totalEmployees > 0
                    ? Math.Round((double)totalPublications / totalEmployees, 1)
                    : 0
            };

            vm.TopAuthors = await _context.PublicationAuthors
                .GroupBy(pa => new { pa.Employee.LastName, pa.Employee.FirstName, pa.Employee.MiddleName })
                .Select(g => new EmployeeStatItem
                {
                    FullName = g.Key.LastName + " " + g.Key.FirstName + " " + (g.Key.MiddleName ?? ""),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();

            vm.ByYear = await _context.Publications
                .GroupBy(p => p.Year)
                .Select(g => new YearStatItem { Year = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Year)
                .ToListAsync();

            vm.ByType = await _context.Publications
                .GroupBy(p => p.Type)
                .Select(g => new TypeStatItem { TypeName = g.Key.ToString(), Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            foreach (var item in vm.ByType)
            {
                item.TypeName = GetPublicationTypeName(item.TypeName);
            }

            vm.TopJournals = await _context.Publications
                .Where(p => p.JournalId != null)
                .GroupBy(p => p.Journal!.Name)
                .Select(g => new JournalStatItem { JournalName = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToListAsync();

            return vm;
        }

        private static string GetPublicationTypeName(string typeName)
        {
            return typeName switch
            {
                "Article" => "Статья",
                "Monograph" => "Монография",
                "ConferenceAbstract" => "Тезисы доклада",
                "TextBook" => "Учебное пособие",
                "Patent" => "Патент",
                _ => "Другое"
            };
        }
    }
}
