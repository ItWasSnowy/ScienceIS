# ScienceIS — Документация проекта (основа для диплома)

## 1. Общие сведения

**ScienceIS** — веб-приложение на **ASP.NET Core MVC (.NET 8)** для ведения базы научных публикаций, сотрудников и журналов. Система поддерживает:

- каталог публикаций с вложенными файлами
- привязку авторов (сотрудников) к публикациям (многие-ко-многим)
- поиск и фильтрацию публикаций
- отчётность и выгрузку отчётов в Excel
- аутентификацию и ролевую авторизацию (ASP.NET Core Identity)

### 1.1. Технологический стек

- ASP.NET Core MVC (.NET 8)
- Entity Framework Core + SQL Server
- ASP.NET Core Identity (таблицы пользователей/ролей)
- ClosedXML (генерация Excel)
- Bootstrap 5 + Bootstrap Icons

## 2. Архитектура и структура проекта

### 2.1. Архитектурный стиль

Проект реализован в стиле **классического ASP.NET Core MVC**:

- **Controllers** — обработка HTTP-запросов, orchestration бизнес-логики
- **Models** — доменные сущности и перечисления, соответствующие БД
- **ViewModels** — модели представления для форм/страниц отчётов/аккаунта
- **Views** — Razor-шаблоны UI
- **Services** — прикладные сервисы (Excel export, Identity seeding)
- **Data** — `ApplicationDbContext`, конфигурация EF Core и seed данных

Это удобно для дипломной работы, т.к. хорошо прослеживаются:

- поток данных (Controller → DbContext → View)
- модель предметной области
- отдельные сервисы для «тяжёлых» операций (экспорт)

### 2.2. Структура каталогов (фактическая)

```
ScienceIS/
  Controllers/
    AccountController.cs
    EmployeesController.cs
    HomeController.cs
    JournalsController.cs
    PublicationsController.cs
    ReportsController.cs
    SearchController.cs
    UsersController.cs

  Data/
    ApplicationDbContext.cs

  Models/
    Auth/
      ApplicationUser.cs
      AppRoles.cs
    ViewModels/
      AccountViewModels.cs
      ... (ViewModels для отчётов/поиска)
    Employee.cs
    Journal.cs
    Publication.cs
    PublicationAuthor.cs
    PublicationFile.cs

  Services/
    ExcelExportService.cs
    IdentitySeedService.cs

  Views/
    Account/ (Login/Register/AccessDenied)
    Users/ (управление пользователями)
    Reports/ (страницы отчётов)
    ...

  wwwroot/
    css/app-shell.css
    uploads/ (папка создаётся в рантайме)
```

### 2.3. Точка входа и конфигурация приложения

Основная точка входа — файл `Program.cs`.

#### Листинг: `Program.cs` (настройка DI, EF Core, Identity, cookies, миграции и seed)

```csharp
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ScienceIS.Data;
using ScienceIS.Models.Auth;
using ScienceIS.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.LogoutPath = "/Account/Logout";
});

builder.Services.AddScoped<ExcelExportService>();
builder.Services.AddScoped<IdentitySeedService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
    var identitySeedService = scope.ServiceProvider.GetRequiredService<IdentitySeedService>();
    await identitySeedService.SeedAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

**Пояснения к листингу:**

- EF Core подключается через `AddDbContext<ApplicationDbContext>` и строку `DefaultConnection`
- Identity подключается через `AddIdentity<ApplicationUser, IdentityRole>`
- cookie-пути вынесены в `ConfigureApplicationCookie`
- при старте выполняются миграции и seeding (`db.Database.Migrate()`, `SeedAsync()`)

## 3. Модель данных (предметная область) и БД

### 3.1. Ключевые сущности

- `Employee` — сотрудник (автор)
- `Publication` — публикация
- `Journal` — журнал
- `PublicationAuthor` — связь «публикация ↔ автор» (многие-ко-многим + порядок авторов)
- `PublicationFile` — вложенные файлы публикации
- `ApplicationUser` — пользователь системы (Identity)

### 3.2. ER-описание (текстовая диаграмма)

- `Journal (1) — (0..*) Publication`
- `Publication (1) — (0..*) PublicationFile`
- `Employee (1) — (0..*) PublicationAuthor`
- `Publication (1) — (0..*) PublicationAuthor`

`PublicationAuthor` реализует многие-ко-многим между `Publication` и `Employee` и хранит поле `Order`.

### 3.2.1. ER-диаграмма (PlantUML)

Ниже приведён код диаграммы в формате **PlantUML**. Его можно вставить на сайт PlantUML (или в плагин IDE) для генерации изображения.

```plantuml
@startuml
hide circle
skinparam linetype ortho
skinparam shadowing false

entity "Employee" as Employee {
  * Id : int
  --
  LastName : string
  FirstName : string
  MiddleName : string?
  Position : string
  AcademicDegree : string?
  Department : string?
  Email : string?
  Phone : string?
}

entity "Publication" as Publication {
  * Id : int
  --
  Title : string
  Abstract : string?
  Year : int
  JournalId : int?
  Volume : string?
  Issue : string?
  Pages : string?
  DOI : string?
  Type : PublicationType
  CreatedAt : datetime
}

entity "Journal" as Journal {
  * Id : int
  --
  Name : string
  ISSN : string?
  Publisher : string?
  Country : string?
}

entity "PublicationAuthor" as PublicationAuthor {
  * PublicationId : int
  * EmployeeId : int
  --
  Order : int
}

entity "PublicationFile" as PublicationFile {
  * Id : int
  --
  FileName : string
  StoredFileName : string
  ContentType : string
  FileSize : long
  UploadedAt : datetime
  PublicationId : int
}

entity "AspNetUsers\n(ApplicationUser)" as AspNetUsers {
  * Id : string
  --
  UserName : string
  Email : string
  FullName : string
  PasswordHash : string
}

entity "AspNetRoles" as AspNetRoles {
  * Id : string
  --
  Name : string
}

entity "AspNetUserRoles" as AspNetUserRoles {
  * UserId : string
  * RoleId : string
}

' Доменные связи
Journal ||--o{ Publication : publishes
Publication ||--o{ PublicationFile : has
Publication ||--o{ PublicationAuthor : includes
Employee ||--o{ PublicationAuthor : writes

' Identity связи
AspNetUsers ||--o{ AspNetUserRoles
AspNetRoles ||--o{ AspNetUserRoles

@enduml
```

### 3.3. Листинги доменных моделей

#### Листинг: `Employee.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace ScienceIS.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите фамилию")]
        [Display(Name = "Фамилия")]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите имя")]
        [Display(Name = "Имя")]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Отчество")]
        [StringLength(100)]
        public string? MiddleName { get; set; }

        [Required(ErrorMessage = "Укажите должность")]
        [Display(Name = "Должность")]
        [StringLength(200)]
        public string Position { get; set; } = string.Empty;

        [Display(Name = "Учёная степень")]
        [StringLength(200)]
        public string? AcademicDegree { get; set; }

        [Display(Name = "Отдел")]
        [StringLength(200)]
        public string? Department { get; set; }

        [Display(Name = "Email")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        [StringLength(200)]
        public string? Email { get; set; }

        [Display(Name = "Телефон")]
        [StringLength(50)]
        public string? Phone { get; set; }

        [Display(Name = "ФИО")]
        public string FullName => $"{LastName} {FirstName} {MiddleName}".TrimEnd();

        public ICollection<PublicationAuthor> PublicationAuthors { get; set; } = new List<PublicationAuthor>();
    }
}
```

#### Листинг: `Publication.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace ScienceIS.Models
{
    public class Publication
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название публикации")]
        [Display(Name = "Название")]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        [Display(Name = "Аннотация")]
        public string? Abstract { get; set; }

        [Required(ErrorMessage = "Укажите год публикации")]
        [Display(Name = "Год")]
        [Range(1900, 2100, ErrorMessage = "Укажите корректный год")]
        public int Year { get; set; }

        [Display(Name = "Журнал")]
        public int? JournalId { get; set; }
        public Journal? Journal { get; set; }

        [Display(Name = "Том")]
        [StringLength(50)]
        public string? Volume { get; set; }

        [Display(Name = "Номер")]
        [StringLength(50)]
        public string? Issue { get; set; }

        [Display(Name = "Страницы")]
        [StringLength(50)]
        public string? Pages { get; set; }

        [Display(Name = "DOI")]
        [StringLength(200)]
        public string? DOI { get; set; }

        [Display(Name = "Тип публикации")]
        public PublicationType Type { get; set; } = PublicationType.Article;

        [Display(Name = "Дата добавления")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<PublicationAuthor> PublicationAuthors { get; set; } = new List<PublicationAuthor>();
        public ICollection<PublicationFile> Files { get; set; } = new List<PublicationFile>();
    }

    public enum PublicationType
    {
        [Display(Name = "Статья")]
        Article,
        [Display(Name = "Монография")]
        Monograph,
        [Display(Name = "Тезисы доклада")]
        ConferenceAbstract,
        [Display(Name = "Учебное пособие")]
        TextBook,
        [Display(Name = "Патент")]
        Patent,
        [Display(Name = "Другое")]
        Other
    }
}
```

#### Листинг: `PublicationAuthor.cs` (связь многие-ко-многим)

```csharp
namespace ScienceIS.Models
{
    public class PublicationAuthor
    {
        public int PublicationId { get; set; }
        public Publication Publication { get; set; } = null!;

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;

        public int Order { get; set; }
    }
}
```

#### Листинг: `PublicationFile.cs` (вложенные файлы)

```csharp
using System.ComponentModel.DataAnnotations;

namespace ScienceIS.Models
{
    public class PublicationFile
    {
        public int Id { get; set; }

        [Display(Name = "Имя файла")]
        [StringLength(300)]
        public string FileName { get; set; } = string.Empty;

        [StringLength(500)]
        public string StoredFileName { get; set; } = string.Empty;

        [StringLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public int PublicationId { get; set; }
        public Publication Publication { get; set; } = null!;
    }
}
```

### 3.4. Контекст данных EF Core

#### Листинг: `ApplicationDbContext.cs` (EF + IdentityDbContext)

```csharp
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ScienceIS.Models.Auth;
using ScienceIS.Models;

namespace ScienceIS.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Publication> Publications => Set<Publication>();
        public DbSet<Journal> Journals => Set<Journal>();
        public DbSet<PublicationAuthor> PublicationAuthors => Set<PublicationAuthor>();
        public DbSet<PublicationFile> PublicationFiles => Set<PublicationFile>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PublicationAuthor>()
                .HasKey(pa => new { pa.PublicationId, pa.EmployeeId });

            modelBuilder.Entity<PublicationAuthor>()
                .HasOne(pa => pa.Publication)
                .WithMany(p => p.PublicationAuthors)
                .HasForeignKey(pa => pa.PublicationId);

            modelBuilder.Entity<PublicationAuthor>()
                .HasOne(pa => pa.Employee)
                .WithMany(e => e.PublicationAuthors)
                .HasForeignKey(pa => pa.EmployeeId);

            modelBuilder.Entity<Publication>()
                .HasOne(p => p.Journal)
                .WithMany(j => j.Publications)
                .HasForeignKey(p => p.JournalId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<PublicationFile>()
                .HasOne(f => f.Publication)
                .WithMany(p => p.Files)
                .HasForeignKey(f => f.PublicationId)
                .OnDelete(DeleteBehavior.Cascade);

            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Journal>().HasData(
                new Journal { Id = 1, Name = "Доклады Академии наук", ISSN = "0869-5652", Publisher = "РАН", Country = "Россия" },
                new Journal { Id = 2, Name = "Успехи физических наук", ISSN = "0042-1294", Publisher = "РАН", Country = "Россия" },
                new Journal { Id = 3, Name = "Журнал экспериментальной и теоретической физики", ISSN = "0044-4510", Publisher = "РАН", Country = "Россия" },
                new Journal { Id = 4, Name = "Nature", ISSN = "0028-0836", Publisher = "Springer Nature", Country = "UK" },
                new Journal { Id = 5, Name = "Science", ISSN = "0036-8075", Publisher = "AAAS", Country = "USA" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, LastName = "Иванов", FirstName = "Алексей", MiddleName = "Петрович", Position = "Ведущий научный сотрудник", AcademicDegree = "д.ф.-м.н.", Department = "Отдел теоретической физики", Email = "ivanov@institute.ru" },
                new Employee { Id = 2, LastName = "Петрова", FirstName = "Мария", MiddleName = "Сергеевна", Position = "Старший научный сотрудник", AcademicDegree = "к.х.н.", Department = "Отдел химии", Email = "petrova@institute.ru" },
                new Employee { Id = 3, LastName = "Сидоров", FirstName = "Дмитрий", MiddleName = "Иванович", Position = "Научный сотрудник", AcademicDegree = "к.ф.-м.н.", Department = "Отдел теоретической физики", Email = "sidorov@institute.ru" }
            );

            modelBuilder.Entity<Publication>().HasData(
                new Publication { Id = 1, Title = "Исследование квантовых эффектов в наноструктурах", Year = 2023, JournalId = 1, Volume = "508", Issue = "3", Pages = "45-52", Type = PublicationType.Article, CreatedAt = new DateTime(2023, 6, 15) },
                new Publication { Id = 2, Title = "Новые методы синтеза полимерных материалов", Year = 2023, JournalId = 2, Volume = "193", Issue = "7", Pages = "721-740", Type = PublicationType.Article, CreatedAt = new DateTime(2023, 9, 20) },
                new Publication { Id = 3, Title = "Математическое моделирование процессов теплообмена", Year = 2024, JournalId = 3, Volume = "165", Issue = "1", Pages = "112-128", Type = PublicationType.Article, CreatedAt = new DateTime(2024, 1, 10) },
                new Publication { Id = 4, Title = "Влияние магнитного поля на свойства сверхпроводников", Year = 2024, JournalId = 1, Volume = "512", Issue = "1", Pages = "15-23", Type = PublicationType.Article, CreatedAt = new DateTime(2024, 3, 5) }
            );

            modelBuilder.Entity<PublicationAuthor>().HasData(
                new PublicationAuthor { PublicationId = 1, EmployeeId = 1, Order = 1 },
                new PublicationAuthor { PublicationId = 1, EmployeeId = 3, Order = 2 },
                new PublicationAuthor { PublicationId = 2, EmployeeId = 2, Order = 1 },
                new PublicationAuthor { PublicationId = 3, EmployeeId = 1, Order = 1 },
                new PublicationAuthor { PublicationId = 3, EmployeeId = 3, Order = 2 },
                new PublicationAuthor { PublicationId = 4, EmployeeId = 3, Order = 1 },
                new PublicationAuthor { PublicationId = 4, EmployeeId = 1, Order = 2 }
            );
        }
    }
}
```

## 4. Аутентификация и авторизация (Identity + роли)

### 4.1. Пользователь Identity

#### Листинг: `ApplicationUser.cs`

```csharp
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ScienceIS.Models.Auth
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;
    }
}
```

### 4.2. Роли

#### Листинг: `AppRoles.cs`

```csharp
namespace ScienceIS.Models.Auth
{
    public static class AppRoles
    {
        public const string Manager = "Manager";
        public const string Worker = "Worker";
        public const string User = "User";
    }
}
```

**Guest** — это *не* роль в базе, а состояние «неавторизован». Для него используется отсутствие cookie.

### 4.3. Seed ролей и стартовых аккаунтов

#### Листинг: `IdentitySeedService.cs`

```csharp
using Microsoft.AspNetCore.Identity;
using ScienceIS.Models.Auth;

namespace ScienceIS.Services
{
    public class IdentitySeedService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentitySeedService(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {
            var roles = new[] { AppRoles.Manager, AppRoles.Worker, AppRoles.User };
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            await EnsureUserAsync("manager@scienceis.local", "Manager123!", "Системный менеджер", AppRoles.Manager);
            await EnsureUserAsync("worker@scienceis.local", "Worker123!", "Научный работник", AppRoles.Worker);
            await EnsureUserAsync("user@scienceis.local", "User123!", "Пользователь системы", AppRoles.User);
        }

        private async Task EnsureUserAsync(string email, string password, string fullName, string role)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = fullName,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
                }
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (!roles.Contains(role))
            {
                await _userManager.AddToRoleAsync(user, role);
            }
        }
    }
}
```

### 4.4. Контроллер аккаунта

#### Листинг: `AccountController.cs` (вход/регистрация/выход)

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ScienceIS.Models.Auth;
using ScienceIS.Models.ViewModels;

namespace ScienceIS.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, false);
            if (result.Succeeded)
            {
                if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Неверный email или пароль");
            return View(model);
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new RegisterViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                EmailConfirmed = true
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, AppRoles.User);
                await _signInManager.SignInAsync(user, false);
                TempData["Success"] = "Регистрация успешно завершена";
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
```

### 4.5. Управление пользователями (для Manager)

#### Листинг: `UsersController.cs`

```csharp
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ScienceIS.Models.Auth;
using ScienceIS.Models.ViewModels;

namespace ScienceIS.Controllers
{
    [Authorize(Roles = AppRoles.Manager)]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);
            var users = _userManager.Users.OrderBy(u => u.FullName).ToList();
            var items = new List<UserManagementItemViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                items.Add(new UserManagementItemViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? AppRoles.User,
                    IsCurrentUser = user.Id == currentUserId
                });
            }

            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRole(UserRoleUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные для изменения роли";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                TempData["Error"] = "Пользователь не найден";
                return RedirectToAction(nameof(Index));
            }

            if (_userManager.GetUserId(User) == user.Id)
            {
                TempData["Error"] = "Нельзя изменить собственную роль";
                return RedirectToAction(nameof(Index));
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, roles);
            }

            await _userManager.AddToRoleAsync(user, model.Role);
            TempData["Success"] = "Роль пользователя обновлена";
            return RedirectToAction(nameof(Index));
        }
    }
}
```

## 5. Контроллеры предметной области и важные методы

### 5.1. Главная страница

#### Листинг: `HomeController.cs` (агрегирующие метрики и последние публикации)

```csharp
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
```

### 5.2. Сотрудники (CRUD + ролевой доступ)

Контроллер сотрудников защищён атрибутом:

```csharp
[Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
```

Это означает: доступ к управлению сотрудниками есть только у Manager/Worker.

### 5.3. Публикации: публичный просмотр + закрытое редактирование

Ключевая идея: **гости и авторизованные пользователи** могут смотреть список/детали, но **создание/редактирование/удаление** доступно только ролям Manager/Worker.

#### Фрагмент: `PublicationsController.cs` (доступ к действиям)

```csharp
[AllowAnonymous]
public async Task<IActionResult> Index() { ... }

[AllowAnonymous]
public async Task<IActionResult> Details(int? id) { ... }

[Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
public async Task<IActionResult> Create() { ... }

[Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
[HttpPost]
public async Task<IActionResult> Create(PublicationViewModel vm) { ... }

[AllowAnonymous]
public async Task<IActionResult> DownloadFile(int id) { ... }
```

#### Важный метод: сохранение загруженных файлов

```csharp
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
```

## 6. Отчётность и экспорт в Excel

### 6.1. Сервис экспорта

Экспорт вынесен в отдельный сервис `ExcelExportService`, чтобы:

- разгрузить контроллеры
- избежать дублирования кода
- сохранить единый стиль отчётных файлов

#### Листинг: `ExcelExportService.cs` (ключевые методы)

> Ниже приведён *реальный* код сервиса, используемый в проекте.

```csharp
using ClosedXML.Excel;
using ScienceIS.Models;
using ScienceIS.Models.ViewModels;

namespace ScienceIS.Services
{
    public class ExcelExportService
    {
        public byte[] ExportEmployeeReport(EmployeeReportViewModel model)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("По сотруднику");

            sheet.Cell(1, 1).Value = "Отчёт по сотруднику";
            sheet.Cell(2, 1).Value = "Сотрудник";
            sheet.Cell(2, 2).Value = model.Employee.FullName;
            sheet.Cell(3, 1).Value = "Должность";
            sheet.Cell(3, 2).Value = model.Employee.Position;
            sheet.Cell(4, 1).Value = "Количество публикаций";
            sheet.Cell(4, 2).Value = model.Publications.Count;

            var headerRow = 6;
            sheet.Cell(headerRow, 1).Value = "№";
            sheet.Cell(headerRow, 2).Value = "Название";
            sheet.Cell(headerRow, 3).Value = "Журнал";
            sheet.Cell(headerRow, 4).Value = "Год";
            sheet.Cell(headerRow, 5).Value = "Тип";
            sheet.Cell(headerRow, 6).Value = "Соавторы";
            sheet.Cell(headerRow, 7).Value = "DOI";

            for (var i = 0; i < model.Publications.Count; i++)
            {
                var publication = model.Publications[i];
                var row = headerRow + 1 + i;

                sheet.Cell(row, 1).Value = i + 1;
                sheet.Cell(row, 2).Value = publication.Title;
                sheet.Cell(row, 3).Value = publication.Journal?.Name ?? "—";
                sheet.Cell(row, 4).Value = publication.Year;
                sheet.Cell(row, 5).Value = GetPublicationTypeName(publication.Type);
                sheet.Cell(row, 6).Value = string.Join(", ", publication.PublicationAuthors
                    .OrderBy(pa => pa.Order)
                    .Select(pa => pa.Employee.FullName)
                    .Where(name => name != model.Employee.FullName));
                sheet.Cell(row, 7).Value = publication.DOI ?? string.Empty;
            }

            FormatWorkbook(sheet, headerRow, 7);
            return SaveWorkbook(workbook);
        }

        public byte[] ExportYearReport(YearReportViewModel model)
        {
            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("По году");

            sheet.Cell(1, 1).Value = "Отчёт по году";
            sheet.Cell(2, 1).Value = "Год";
            sheet.Cell(2, 2).Value = model.Year;
            sheet.Cell(3, 1).Value = "Количество публикаций";
            sheet.Cell(3, 2).Value = model.Count;

            var headerRow = 5;
            sheet.Cell(headerRow, 1).Value = "№";
            sheet.Cell(headerRow, 2).Value = "Название";
            sheet.Cell(headerRow, 3).Value = "Авторы";
            sheet.Cell(headerRow, 4).Value = "Журнал";
            sheet.Cell(headerRow, 5).Value = "Тип";
            sheet.Cell(headerRow, 6).Value = "DOI";

            for (var i = 0; i < model.Publications.Count; i++)
            {
                var publication = model.Publications[i];
                var row = headerRow + 1 + i;

                sheet.Cell(row, 1).Value = i + 1;
                sheet.Cell(row, 2).Value = publication.Title;
                sheet.Cell(row, 3).Value = string.Join(", ", publication.PublicationAuthors
                    .OrderBy(pa => pa.Order)
                    .Select(pa => pa.Employee.FullName));
                sheet.Cell(row, 4).Value = publication.Journal?.Name ?? "—";
                sheet.Cell(row, 5).Value = GetPublicationTypeName(publication.Type);
                sheet.Cell(row, 6).Value = publication.DOI ?? string.Empty;
            }

            FormatWorkbook(sheet, headerRow, 6);
            return SaveWorkbook(workbook);
        }

        public byte[] ExportStatistics(StatisticsViewModel model)
        {
            using var workbook = new XLWorkbook();

            var summarySheet = workbook.Worksheets.Add("Сводка");
            summarySheet.Cell(1, 1).Value = "Общая статистика";
            summarySheet.Cell(3, 1).Value = "Всего публикаций";
            summarySheet.Cell(3, 2).Value = model.TotalPublications;
            summarySheet.Cell(4, 1).Value = "Всего сотрудников";
            summarySheet.Cell(4, 2).Value = model.TotalEmployees;
            summarySheet.Cell(5, 1).Value = "Всего журналов";
            summarySheet.Cell(5, 2).Value = model.TotalJournals;
            summarySheet.Cell(6, 1).Value = "Среднее публикаций на сотрудника";
            summarySheet.Cell(6, 2).Value = model.AvgPublicationsPerEmployee;
            summarySheet.Columns().AdjustToContents();

            var authorsSheet = workbook.Worksheets.Add("Топ авторов");
            FillSimpleTable(authorsSheet, "Топ авторов", new[] { "№", "Автор", "Публикаций" },
                model.TopAuthors.Select((item, index) => new object[] { index + 1, item.FullName, item.Count }).ToList());

            var yearsSheet = workbook.Worksheets.Add("По годам");
            FillSimpleTable(yearsSheet, "Динамика по годам", new[] { "Год", "Публикаций" },
                model.ByYear.Select(item => new object[] { item.Year, item.Count }).ToList());

            var typesSheet = workbook.Worksheets.Add("По типам");
            FillSimpleTable(typesSheet, "Распределение по типам", new[] { "Тип", "Публикаций" },
                model.ByType.Select(item => new object[] { item.TypeName, item.Count }).ToList());

            var journalsSheet = workbook.Worksheets.Add("Топ журналов");
            FillSimpleTable(journalsSheet, "Топ журналов", new[] { "Журнал", "Публикаций" },
                model.TopJournals.Select(item => new object[] { item.JournalName, item.Count }).ToList());

            return SaveWorkbook(workbook);
        }

        private static void FillSimpleTable(IXLWorksheet sheet, string title, string[] headers, List<object[]> rows)
        {
            sheet.Cell(1, 1).Value = title;
            var headerRow = 3;
            for (var i = 0; i < headers.Length; i++)
            {
                sheet.Cell(headerRow, i + 1).Value = headers[i];
            }

            for (var rowIndex = 0; rowIndex < rows.Count; rowIndex++)
            {
                for (var colIndex = 0; colIndex < rows[rowIndex].Length; colIndex++)
                {
                    sheet.Cell(headerRow + 1 + rowIndex, colIndex + 1).Value = rows[rowIndex][colIndex]?.ToString() ?? string.Empty;
                }
            }

            FormatWorkbook(sheet, headerRow, headers.Length);
        }

        private static void FormatWorkbook(IXLWorksheet sheet, int headerRow, int columnCount)
        {
            var titleRange = sheet.Range(1, 1, 1, columnCount);
            titleRange.Merge();
            titleRange.Style.Font.Bold = true;
            titleRange.Style.Font.FontSize = 16;
            titleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#EEF2FF");
            titleRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var headers = sheet.Range(headerRow, 1, headerRow, columnCount);
            headers.Style.Font.Bold = true;
            headers.Style.Fill.BackgroundColor = XLColor.FromHtml("#4F46E5");
            headers.Style.Font.FontColor = XLColor.White;
            headers.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            var usedRange = sheet.RangeUsed();
            if (usedRange != null)
            {
                usedRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                usedRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            }

            sheet.SheetView.FreezeRows(headerRow);
            sheet.Columns().AdjustToContents();
        }

        private static byte[] SaveWorkbook(XLWorkbook workbook)
        {
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        private static string GetPublicationTypeName(PublicationType type)
        {
            return type switch
            {
                PublicationType.Article => "Статья",
                PublicationType.Monograph => "Монография",
                PublicationType.ConferenceAbstract => "Тезисы доклада",
                PublicationType.TextBook => "Учебное пособие",
                PublicationType.Patent => "Патент",
                _ => "Другое"
            };
        }
    }
}
```

### 6.2. Контроллер отчётов (доступ по ролям)

Отчёты доступны только Manager/Worker:

```csharp
[Authorize(Roles = $"{AppRoles.Manager},{AppRoles.Worker}")]
public class ReportsController : Controller
{
    ...
}
```

## 7. Безопасность

### 7.1. Модель угроз и ограничения

- **Гость** не может изменять данные (сотрудники, журналы, публикации) и формировать отчёты
- Все критические действия защищены `[Authorize(Roles = ...)]`
- Для аутентификации используется cookie, стандартный механизм ASP.NET Core Identity

### 7.2. Разграничение прав (фактическое)

- **Employees/Journals/Reports**: только `Manager, Worker`
- **Publications**:
  - `Index`, `Details`, `DownloadFile`: `[AllowAnonymous]`
  - `Create/Edit/Delete/DeleteFile`: `[Authorize(Roles = Manager,Worker)]`
- **Users**: `[Authorize(Roles = Manager)]`

## 8. UI/UX и навигация

### 8.1. Основная идея

UI разделён на 2 режима:

- **Public shell** (гость): упрощённая навигация «Главная/Публикации/Поиск/Войти/Регистрация»
- **App shell** (авторизованный): боковое меню, топбар, рабочее пространство

### 8.2. Ключевые файлы UI

- `Views/Shared/_Layout.cshtml` — единая оболочка приложения (public/app)
- `wwwroot/css/app-shell.css` — стили оболочки и auth-экранов
- `Views/Account/Login.cshtml`, `Register.cshtml` — страницы входа/регистрации

## 9. Инструкции по запуску

### 9.1. Настройка подключения к БД

Файл `appsettings.json` содержит строку подключения `DefaultConnection`.

Приложение при старте выполняет:

- `db.Database.Migrate()` — применяет миграции
- `IdentitySeedService.SeedAsync()` — создаёт роли и стартовых пользователей

### 9.2. Запуск

- Открыть решение в Visual Studio / Rider
- Убедиться, что доступен SQL Server и корректен `DefaultConnection`
- Выполнить `dotnet run`

### 9.3. Тестовые учётные записи

- `manager@scienceis.local` / `Manager123!`
- `worker@scienceis.local` / `Worker123!`
- `user@scienceis.local` / `User123!`

## 10. Сценарии использования (use-cases)

### 10.0. Диаграмма вариантов использования (PlantUML)

Ниже — код диаграммы вариантов использования (**Use Case**) в формате PlantUML.

```plantuml
@startuml
left to right direction
skinparam shadowing false
skinparam actorStyle awesome

actor "Гость\n(Guest)" as Guest
actor "Пользователь\n(User)" as User
actor "Сотрудник\n(Worker)" as Worker
actor "Менеджер\n(Manager)" as Manager

rectangle "ScienceIS" {
  usecase "Просмотр публикаций" as UC_ViewPubs
  usecase "Просмотр деталей публикации" as UC_ViewDetails
  usecase "Скачивание файла публикации" as UC_Download
  usecase "Поиск публикаций" as UC_Search

  usecase "Регистрация" as UC_Register
  usecase "Вход" as UC_Login
  usecase "Выход" as UC_Logout

  usecase "Управление сотрудниками\n(CRUD)" as UC_Employees
  usecase "Управление журналами\n(CRUD)" as UC_Journals
  usecase "Управление публикациями\n(CRUD + файлы)" as UC_Publications
  usecase "Формирование отчётов" as UC_Reports
  usecase "Экспорт отчётов в Excel" as UC_Export
  usecase "Управление пользователями\nи ролями" as UC_Users
}

Guest --> UC_ViewPubs
Guest --> UC_ViewDetails
Guest --> UC_Download
Guest --> UC_Search
Guest --> UC_Login
Guest --> UC_Register

User --> UC_ViewPubs
User --> UC_ViewDetails
User --> UC_Download
User --> UC_Search
User --> UC_Logout

Worker --> UC_Employees
Worker --> UC_Journals
Worker --> UC_Publications
Worker --> UC_Reports
Worker --> UC_Export
Worker --> UC_Logout

Manager --> UC_Employees
Manager --> UC_Journals
Manager --> UC_Publications
Manager --> UC_Reports
Manager --> UC_Export
Manager --> UC_Users
Manager --> UC_Logout

UC_Export ..> UC_Reports : <<include>>
UC_Download ..> UC_ViewDetails : <<extend>>

@enduml
```

### 10.1. Гость

1. Открывает главную страницу
2. Переходит в каталог публикаций
3. Открывает карточку публикации
4. Скачивает файл публикации
5. Использует поиск (фильтр по автору/названию/году/журналу)

### 10.2. Пользователь (роль User)

1. Регистрируется
2. Авторизуется
3. Использует публичные разделы + интерфейс авторизованного пользователя

### 10.3. Сотрудник (роль Worker)

1. Авторизуется
2. Добавляет/редактирует публикации
3. Загружает файлы публикаций
4. Формирует отчёты и выгружает их в Excel

### 10.4. Менеджер (роль Manager)

1. Авторизуется
2. Управляет справочниками (сотрудники/журналы)
3. Управляет пользователями и меняет роли

## 11. Раздел «для диплома»: что можно дополнить

Чтобы документ превратился в полноценную дипломную записку, обычно добавляют:

- постановку задачи (цель/задачи/ограничения)
- сравнение с аналогами
- формальные диаграммы (UML Use Case, Class diagram, Sequence)
- оценку безопасности/рисков
- оценку производительности и масштабируемости
- план тестирования

Если ты хочешь — я могу:

- добавить UML в формате PlantUML прямо в этот Markdown (чтобы можно было генерировать картинки)
- добавить полноценный раздел тестирования (unit/integration/manual) под текущий проект
- добавить таблицу требований и трассировку требований → модулей → методов
