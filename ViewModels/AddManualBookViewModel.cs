using System.ComponentModel.DataAnnotations;
using BookTracker.Models;

namespace BookTracker.ViewModels
{
    public class AddManualBookViewModel
    {
        // Temel Kitap Bilgileri
        [Required(ErrorMessage = "Kitap adı zorunludur")]
        [StringLength(500, ErrorMessage = "Kitap adı en fazla 500 karakter olabilir")]
        [Display(Name = "Kitap Adı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Yazar bilgisi zorunludur")]
        [StringLength(300, ErrorMessage = "Yazar bilgisi en fazla 300 karakter olabilir")]
        [Display(Name = "Yazar(lar)")]
        public string Authors { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir")]
        [Display(Name = "Açıklama")]
        public string? Description { get; set; }

        [Url(ErrorMessage = "Geçerli bir URL girin")]
        [StringLength(1000, ErrorMessage = "URL en fazla 1000 karakter olabilir")]
        [Display(Name = "Kapak Resmi URL")]
        public string? ThumbnailUrl { get; set; }

        // Ek Kitap Bilgileri
        [DataType(DataType.Date)]
        [Display(Name = "Yayın Tarihi")]
        public DateTime? PublishedDate { get; set; }

        [Range(1, 10000, ErrorMessage = "Sayfa sayısı 1 ile 10000 arasında olmalıdır")]
        [Display(Name = "Sayfa Sayısı")]
        public int? PageCount { get; set; }

        [StringLength(500, ErrorMessage = "Kategori bilgisi en fazla 500 karakter olabilir")]
        [Display(Name = "Kategoriler")]
        public string? Categories { get; set; }

        [StringLength(10, ErrorMessage = "Dil kodu en fazla 10 karakter olabilir")]
        [Display(Name = "Dil")]
        public string? Language { get; set; }

        [StringLength(13, ErrorMessage = "ISBN-10 en fazla 13 karakter olabilir")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "ISBN-10 10 haneli sayı olmalıdır")]
        [Display(Name = "ISBN-10")]
        public string? ISBN10 { get; set; }

        [StringLength(17, ErrorMessage = "ISBN-13 en fazla 17 karakter olabilir")]
        [RegularExpression(@"^\d{13}$", ErrorMessage = "ISBN-13 13 haneli sayı olmalıdır")]
        [Display(Name = "ISBN-13")]
        public string? ISBN13 { get; set; }

        // Kullanıcı Okuma Bilgileri
        [Required(ErrorMessage = "Okuma durumu seçilmelidir")]
        [Display(Name = "Okuma Durumu")]
        public ReadingStatus Status { get; set; } = ReadingStatus.Read;

        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır")]
        [Display(Name = "Puanınız")]
        public int? Rating { get; set; }

        [Display(Name = "Favori")]
        public bool IsFavorite { get; set; } = false;

        [StringLength(2000, ErrorMessage = "Notlar en fazla 2000 karakter olabilir")]
        [Display(Name = "Notlarınız")]
        public string? Notes { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Başlama Tarihi")]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Bitiş Tarihi")]
        public DateTime? FinishDate { get; set; }

        public Book ToBook()
        {
            return new Book
            {
                Title = Title ?? string.Empty,
                Authors = Authors ?? string.Empty,
                Description = Description ?? string.Empty,
                ThumbnailUrl = ThumbnailUrl ?? string.Empty,
                PublishedDate = PublishedDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                PageCount = PageCount,
                Categories = Categories ?? string.Empty,
                Language = Language ?? string.Empty,
                ISBN10 = ISBN10 ?? string.Empty,
                ISBN13 = ISBN13 ?? string.Empty,
                GoogleBooksId = Guid.NewGuid().ToString(), // Manuel eklenen kitaplar için unique ID
                CreatedAt = DateTime.UtcNow
            };
        }

        public UserBook ToUserBook(string userId, int bookId)
        {
            return new UserBook
            {
                UserId = userId,
                BookId = bookId,
                Status = Status,
                Rating = Rating,
                IsFavorite = IsFavorite,
                Notes = Notes,
                StartDate = StartDate,
                FinishDate = FinishDate,
                AddedDate = DateTime.UtcNow,
                LastUpdated = DateTime.UtcNow
            };
        }

        public bool ValidateDates()
        {
            // Başlama tarihi bitiş tarihinden sonra olamaz
            if (StartDate.HasValue && FinishDate.HasValue && StartDate > FinishDate)
            {
                return false;
            }

            // Gelecek tarihler olamaz
            var today = DateTime.Today;
            if (StartDate.HasValue && StartDate > today)
            {
                return false;
            }

            if (FinishDate.HasValue && FinishDate > today)
            {
                return false;
            }

            // Yayın tarihi gelecekte olamaz
            if (PublishedDate.HasValue && PublishedDate > today)
            {
                return false;
            }

            return true;
        }

        public bool ValidateStatusConsistency()
        {
            switch (Status)
            {
                case ReadingStatus.Read:
                    // Okunan kitaplar için bitiş tarihi olmalı
                    return FinishDate.HasValue;
                
                case ReadingStatus.CurrentlyReading:
                    // Şu anda okunan kitaplar için başlama tarihi olmalı, bitiş tarihi olmamalı
                    return StartDate.HasValue && !FinishDate.HasValue;
                
                case ReadingStatus.DidNotFinish:
                    // Yarıda bırakılan kitaplar için başlama tarihi olmalı
                    return StartDate.HasValue;
                
                case ReadingStatus.WantToRead:
                default:
                    // Okumak istenen kitaplar için tarih kısıtlaması yok
                    return true;
            }
        }

        public List<string> GetValidationErrors()
        {
            var errors = new List<string>();

            if (!ValidateDates())
            {
                errors.Add("Tarih bilgileri tutarsız. Başlama tarihi bitiş tarihinden önce olmalı ve gelecek tarihler girilemez.");
            }

            if (!ValidateStatusConsistency())
            {
                errors.Add("Okuma durumu ile tarih bilgileri tutarsız.");
            }

            // ISBN format kontrolü
            if (!string.IsNullOrEmpty(ISBN10) && ISBN10.Length != 10)
            {
                errors.Add("ISBN-10 tam olarak 10 haneli olmalıdır.");
            }

            if (!string.IsNullOrEmpty(ISBN13) && ISBN13.Length != 13)
            {
                errors.Add("ISBN-13 tam olarak 13 haneli olmalıdır.");
            }

            return errors;
        }
    }
}
