using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ScienceIS.Models.ViewModels
{
    public class PublicationViewModel
    {
        public Publication Publication { get; set; } = new();
        public List<int> SelectedAuthorIds { get; set; } = new();
        public SelectList? Journals { get; set; }
        public SelectList? Employees { get; set; }
        public List<IFormFile>? UploadedFiles { get; set; }
    }
}
