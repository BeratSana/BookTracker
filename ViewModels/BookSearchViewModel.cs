using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class BookSearchViewModel
    {
        public string SearchQuery { get; set; } = string.Empty;

        public List<GoogleBookItem> Books { get; set; } = new List<GoogleBookItem>();

        public int CurrentPage { get; set; } = 1;

        public int TotalItems { get; set; }

        public int PageSize { get; set; } = 20;

        public List<string> UserLibraryBookIds { get; set; } = new List<string>();

        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;

        public bool HasSearched => !string.IsNullOrEmpty(SearchQuery);

        public bool HasResults => Books.Any();
    }
}
