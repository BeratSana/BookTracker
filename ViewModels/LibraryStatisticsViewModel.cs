using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class LibraryStatisticsViewModel
    {
        public int TotalBooks { get; set; }

        public int ReadBooks { get; set; }

        public int CurrentlyReadingBooks { get; set; }

        public int WantToReadBooks { get; set; }

        public int DidNotFinishBooks { get; set; }

        public int FavoriteBooks { get; set; }

        public double AverageRating { get; set; }

        public int TotalPagesRead { get; set; }

        public List<UserBook> RecentlyAdded { get; set; } = new List<UserBook>();

        public List<UserBook> RecentlyFinished { get; set; } = new List<UserBook>();

        public double ReadPercentage => TotalBooks > 0 ? (double)ReadBooks / TotalBooks * 100 : 0;

        public double CurrentlyReadingPercentage => TotalBooks > 0 ? (double)CurrentlyReadingBooks / TotalBooks * 100 : 0;

        public double WantToReadPercentage => TotalBooks > 0 ? (double)WantToReadBooks / TotalBooks * 100 : 0;

        public double DidNotFinishPercentage => TotalBooks > 0 ? (double)DidNotFinishBooks / TotalBooks * 100 : 0;

        // Statistics.cshtml'de kullanılan alias özellikler
        public int BooksRead => ReadBooks;
        public int CurrentlyReading => CurrentlyReadingBooks;
        public int WantToRead => WantToReadBooks;
        public int DidNotFinish => DidNotFinishBooks;
        
        public DateTime MemberSince { get; set; }
        
        public int BooksReadThisYear { get; set; }
    }
}
