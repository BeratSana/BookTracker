using BookTracker.Models;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace BookTracker.ViewModels
{
    public class AdminBooksIndexViewModel
    {
        public List<AdminBookViewModel> Books { get; set; } = new List<AdminBookViewModel>();

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public int TotalCount { get; set; }

        public string SortBy { get; set; } = "newest";

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }

    public class AdminBookViewModel
    {
        public Book Book { get; set; } = new Book();
        public int UserCount { get; set; }
        public int ReadCount { get; set; }
        public int CurrentlyReadingCount { get; set; }
        public int WantToReadCount { get; set; }
        public double AverageRating { get; set; }
    }

    public class AdminBookDetailsViewModel
    {
        public Book Book { get; set; } = new Book();
        public List<UserBook> UserBooks { get; set; } = new List<UserBook>();
        public int TotalUsers { get; set; }
        public int ReadCount { get; set; }
        public int CurrentlyReadingCount { get; set; }
        public int WantToReadCount { get; set; }
        public int DidNotFinishCount { get; set; }
        public int FavoriteCount { get; set; }
        public double AverageRating { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } = new Dictionary<int, int>();

        // Alias properties for view compatibility
        public int TotalReaders => TotalUsers;
        public int CompletedCount => ReadCount;
        public int ReadingCount => CurrentlyReadingCount;
        public List<UserBook> RecentReaders => UserBooks.OrderByDescending(ub => ub.AddedDate).ToList();
    }

    public class AdminEditBookViewModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Google Books ID")]
        public string GoogleBooksId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Kitap başlığı gereklidir.")]
        [StringLength(500, ErrorMessage = "Başlık en fazla 500 karakter olabilir.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Yazarlar en fazla 1000 karakter olabilir.")]
        [Display(Name = "Yazarlar")]
        public string Authors { get; set; } = string.Empty;

        [StringLength(5000, ErrorMessage = "Açıklama en fazla 5000 karakter olabilir.")]
        [Display(Name = "Açıklama")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Kapak resmi URL'si en fazla 1000 karakter olabilir.")]
        [Display(Name = "Kapak Resmi URL")]
        [DataType(DataType.Url)]
        public string ThumbnailUrl { get; set; } = string.Empty;

        [Display(Name = "Yayın Tarihi")]
        [StringLength(50, ErrorMessage = "Yayın tarihi en fazla 50 karakter olabilir.")]
        public string PublishedDate { get; set; } = string.Empty;

        [Display(Name = "Sayfa Sayısı")]
        [Range(1, 10000, ErrorMessage = "Sayfa sayısı 1 ile 10000 arasında olmalıdır.")]
        public int? PageCount { get; set; }

        [StringLength(500, ErrorMessage = "Kategoriler en fazla 500 karakter olabilir.")]
        [Display(Name = "Kategoriler")]
        public string Categories { get; set; } = string.Empty;

        [StringLength(10, ErrorMessage = "Dil en fazla 10 karakter olabilir.")]
        [Display(Name = "Dil")]
        public string Language { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "ISBN-10 en fazla 20 karakter olabilir.")]
        [Display(Name = "ISBN-10")]
        public string ISBN10 { get; set; } = string.Empty;

        [StringLength(20, ErrorMessage = "ISBN-13 en fazla 20 karakter olabilir.")]
        [Display(Name = "ISBN-13")]
        public string ISBN13 { get; set; } = string.Empty;
    }


}
