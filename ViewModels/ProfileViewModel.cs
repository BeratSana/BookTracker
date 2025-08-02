using System.ComponentModel.DataAnnotations;

namespace BookTracker.ViewModels
{
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Ad gereklidir.")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad gereklidir.")]
        [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Biyografi en fazla 1000 karakter olabilir.")]
        [Display(Name = "Biyografi")]
        [DataType(DataType.MultilineText)]
        public string? Biography { get; set; }

        [Display(Name = "Profil Resmi")]
        public IFormFile? ProfileImage { get; set; }

        // Mevcut profil resmi URL'si (gösterim için)
        public string? ProfileImageUrl { get; set; }
    }
}
