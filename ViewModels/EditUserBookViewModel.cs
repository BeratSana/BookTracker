using BookTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace BookTracker.ViewModels
{
    public class EditUserBookViewModel
    {
        public int Id { get; set; }

        public int UserBookId { get; set; }

        [Display(Name = "Kitap Başlığı")]
        public string BookTitle { get; set; } = string.Empty;

        [Display(Name = "Yazarlar")]
        public string BookAuthors { get; set; } = string.Empty;

        public string BookThumbnailUrl { get; set; } = string.Empty;

        [Required(ErrorMessage = "Okuma durumu seçilmelidir.")]
        [Display(Name = "Okuma Durumu")]
        public ReadingStatus Status { get; set; }

        [Range(1, 5, ErrorMessage = "Puan 1 ile 5 arasında olmalıdır.")]
        [Display(Name = "Puan (1-5)")]
        public int? Rating { get; set; }

        [StringLength(2000, ErrorMessage = "Notlar en fazla 2000 karakter olabilir.")]
        [Display(Name = "Notlarım")]
        [DataType(DataType.MultilineText)]
        public string? Notes { get; set; }

        [Display(Name = "Okumaya Başlama Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [Display(Name = "Okumayı Bitirme Tarihi")]
        [DataType(DataType.Date)]
        public DateTime? FinishDate { get; set; }

        [Display(Name = "Favori")]
        public bool IsFavorite { get; set; }
    }
}
