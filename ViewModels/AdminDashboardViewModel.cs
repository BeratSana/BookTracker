using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }

        public int ActiveUsers { get; set; }

        public int InactiveUsers { get; set; }

        public int TotalBooks { get; set; }

        public int TotalUserBooks { get; set; }

        public int NewUsersLast30Days { get; set; }

        public int NewBooksLast30Days { get; set; }

        public List<PopularBookViewModel> PopularBooks { get; set; } = new List<PopularBookViewModel>();

        public List<ActiveUserViewModel> ActiveUsersStats { get; set; } = new List<ActiveUserViewModel>();

        public List<UserBook> RecentActivities { get; set; } = new List<UserBook>();

        public List<ApplicationUser> RecentUsers { get; set; } = new List<ApplicationUser>();

        public List<Book> RecentBooks { get; set; } = new List<Book>();
    }



    public class ActiveUserViewModel
    {
        public ApplicationUser User { get; set; } = new ApplicationUser();
        public int BookCount { get; set; }
    }

    public class PopularBookViewModel
    {
        public Book Book { get; set; } = new Book();
        public int UserCount { get; set; }
        public double AverageRating { get; set; }
    }
}
