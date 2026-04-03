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
