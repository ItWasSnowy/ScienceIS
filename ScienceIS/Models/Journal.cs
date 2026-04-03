using System.ComponentModel.DataAnnotations;

namespace ScienceIS.Models
{
    public class Journal
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название журнала")]
        [Display(Name = "Название журнала")]
        [StringLength(300)]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "ISSN")]
        [StringLength(20)]
        public string? ISSN { get; set; }

        [Display(Name = "Издательство")]
        [StringLength(300)]
        public string? Publisher { get; set; }

        [Display(Name = "Страна")]
        [StringLength(100)]
        public string? Country { get; set; }

        public ICollection<Publication> Publications { get; set; } = new List<Publication>();
    }
}
