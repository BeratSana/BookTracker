using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<UserBook> RecentlyAddedBooks { get; set; } = new List<UserBook>();

        public List<UserBook> CurrentlyReadingBooks { get; set; } = new List<UserBook>();

        public int TotalBooks { get; set; }

        public int ReadBooks { get; set; }

        public int CurrentlyReadingCount { get; set; }

        public int WantToReadCount { get; set; }

        public bool IsUserLoggedIn => TotalBooks > 0 || RecentlyAddedBooks.Any() || CurrentlyReadingBooks.Any();

        public bool HasBooks => TotalBooks > 0;

        public bool HasCurrentlyReading => CurrentlyReadingBooks.Any();

        public bool HasRecentlyAdded => RecentlyAddedBooks.Any();
    }
}
