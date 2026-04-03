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
