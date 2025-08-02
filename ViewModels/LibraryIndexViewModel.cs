using BookTracker.Models;

namespace BookTracker.ViewModels
{
    // Kütüphane ana sayfası için view model
    public class LibraryIndexViewModel
    {
        // Kullanıcının kitapları
        public List<UserBook> UserBooks { get; set; } = new List<UserBook>();

        // Mevcut durum filtresi
        public ReadingStatus? CurrentStatus { get; set; }

        // Arama terimi
        public string? SearchTerm { get; set; }

        // Mevcut sayfa numarası
        public int CurrentPage { get; set; } = 1;

        // Toplam sayfa sayısı
        public int TotalPages { get; set; }

        // Toplam kitap sayısı
        public int TotalCount { get; set; }

        // Durum filtresi (string format)
        public string? StatusFilter { get; set; }

        // Önceki sayfa var mı?
        public bool HasPreviousPage => CurrentPage > 1;

        // Sonraki sayfa var mı?
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
