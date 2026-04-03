namespace ScienceIS.Models.ViewModels
{
    public class EmployeeReportViewModel
    {
        public Employee Employee { get; set; } = null!;
        public List<Publication> Publications { get; set; } = new();
    }

    public class YearReportViewModel
    {
        public int Year { get; set; }
        public int Count { get; set; }
        public List<Publication> Publications { get; set; } = new();
    }

    public class StatisticsViewModel
    {
        public int TotalPublications { get; set; }
        public int TotalEmployees { get; set; }
        public int TotalJournals { get; set; }
        public double AvgPublicationsPerEmployee { get; set; }
        public List<EmployeeStatItem> TopAuthors { get; set; } = new();
        public List<YearStatItem> ByYear { get; set; } = new();
        public List<TypeStatItem> ByType { get; set; } = new();
        public List<JournalStatItem> TopJournals { get; set; } = new();
    }

    public class EmployeeStatItem
    {
        public string FullName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class YearStatItem
    {
        public int Year { get; set; }
        public int Count { get; set; }
    }

    public class TypeStatItem
    {
        public string TypeName { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class JournalStatItem
    {
        public string JournalName { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
