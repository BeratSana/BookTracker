using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BookTracker.Models
{
    /// <summary>
    /// ASP.NET Core Identity'den türetilmiş kullanıcı modeli.
    /// Temel kullanıcı bilgilerine ek olarak uygulama spesifik alanlar içerir.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// Kullanıcının adı
        /// </summary>
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının soyadı
        /// </summary>
        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Kullanıcının tam adı (hesaplanmış property)
        /// </summary>
        public string FullName => $"{FirstName} {LastName}";

        /// <summary>
        /// Kullanıcının sisteme kayıt olma tarihi
        /// </summary>
        public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Kullanıcının son giriş tarihi
        /// </summary>
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Kullanıcının profil resmi URL'si (opsiyonel)
        /// </summary>
        [StringLength(1000)]
        public string? ProfileImageUrl { get; set; }

        /// <summary>
        /// Kullanıcının biyografisi (opsiyonel)
        /// </summary>
        [StringLength(1000)]
        public string? Biography { get; set; }

        /// <summary>
        /// Kullanıcının aktif olup olmadığı
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Bu kullanıcıya ait kitap ilişkileri
        /// </summary>
        public virtual ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
    }
}