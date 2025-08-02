using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class AdminBooksStatisticsViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalReaders { get; set; }
        public double AverageRating { get; set; }
        public int TotalCategories { get; set; }
        
        public List<BookStatistic> PopularBooks { get; set; } = new();
        public List<BookStatistic> TopRatedBooks { get; set; } = new();
        public Dictionary<string, int> CategoryStatistics { get; set; } = new();
    }

    public class BookStatistic
    {
        public string Title { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public int UserCount { get; set; }
        public double AverageRating { get; set; }
        public int RatingCount { get; set; }
    }

    public class TopRatedBookViewModel
    {
        public Book Book { get; set; } = new Book();
        public int UserCount { get; set; }
        public double AverageRating { get; set; }
        public int RatingCount { get; set; }
    }
}