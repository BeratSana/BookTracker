using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class PopularBooksViewModel
    {
        public List<GoogleBookItem> Books { get; set; } = new List<GoogleBookItem>();

        public List<string> UserLibraryBookIds { get; set; } = new List<string>();

        public bool HasBooks => Books.Any();
    }
}
