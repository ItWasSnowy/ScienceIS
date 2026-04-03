using Microsoft.AspNetCore.Mvc.Rendering;

namespace ScienceIS.Models.ViewModels
{
    public class SearchViewModel
    {
        public string? AuthorName { get; set; }
        public string? Title { get; set; }
        public int? Year { get; set; }
        public int? JournalId { get; set; }
        public SelectList? Journals { get; set; }
        public List<Publication> Results { get; set; } = new();
        public bool Searched { get; set; }
    }
}
