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
