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
