using BookTracker.Models;
using System.ComponentModel.DataAnnotations;

namespace BookTracker.ViewModels
{
    public class AdminUsersIndexViewModel : AdminUsersViewModel
    {
    }

    public class AdminUsersViewModel
    {
        public List<AdminUserViewModel> Users { get; set; } = new List<AdminUserViewModel>();

        public string? SearchTerm { get; set; }

        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }

        public int TotalCount { get; set; }

        public string SortBy { get; set; } = "newest";

        public bool? IsActiveFilter { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }

    public class AdminUserViewModel
    {
        public ApplicationUser User { get; set; } = new ApplicationUser();
        public int BookCount { get; set; }
        public int ReadCount { get; set; }
        public int CurrentlyReadingCount { get; set; }
        public int WantToReadCount { get; set; }
        public double AverageRating { get; set; }
        public DateTime? LastActivity { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
    }

    public class AdminUserDetailsViewModel
    {
        public ApplicationUser User { get; set; } = new ApplicationUser();
        public List<UserBook> UserBooks { get; set; } = new List<UserBook>();
        public int TotalBooks { get; set; }
        public int ReadCount { get; set; }
        public int CurrentlyReadingCount { get; set; }
        public int WantToReadCount { get; set; }
        public int DidNotFinishCount { get; set; }
        public int FavoriteCount { get; set; }
        public double AverageRating { get; set; }
        public DateTime? FirstBookDate { get; set; }
        public DateTime? LastBookDate { get; set; }
        public Dictionary<ReadingStatus, int> StatusDistribution { get; set; } = new Dictionary<ReadingStatus, int>();
        public List<string> Roles { get; set; } = new List<string>();
        public List<UserBook> ReadBooks { get; set; } = new List<UserBook>();
        public List<UserBook> CurrentlyReadingBooks { get; set; } = new List<UserBook>();
        public List<UserBook> WantToReadBooks { get; set; } = new List<UserBook>();
        public List<UserBook> FavoriteBooks { get; set; } = new List<UserBook>();

        // Convenience properties for views
        public string Id => User.Id;
        public string FirstName => User.FirstName;
        public string LastName => User.LastName;
        public string Email => User.Email ?? string.Empty;
        public string? Biography => User.Biography;
        public string? ProfileImageUrl => User.ProfileImageUrl;
        public bool IsActive => User.IsActive;
        public DateTime RegistrationDate => User.RegistrationDate;
        public DateTime? LastLoginDate => User.LastLoginDate;
        
        // Recent books alias
        public List<UserBook> RecentBooks => UserBooks.OrderByDescending(ub => ub.AddedDate).Take(6).ToList();
    }

    public class AdminEditUserViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ad gereklidir.")]
        [StringLength(100, ErrorMessage = "Ad en fazla 100 karakter olabilir.")]
        [Display(Name = "Ad")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Soyad gereklidir.")]
        [StringLength(100, ErrorMessage = "Soyad en fazla 100 karakter olabilir.")]
        [Display(Name = "Soyad")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "E-posta gereklidir.")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [Display(Name = "E-posta")]
        public string Email { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "Biyografi en fazla 500 karakter olabilir.")]
        [Display(Name = "Biyografi")]
        [DataType(DataType.MultilineText)]
        public string? Biography { get; set; }

        [StringLength(500, ErrorMessage = "Profil resmi URL'si en fazla 500 karakter olabilir.")]
        [Display(Name = "Profil Resmi URL")]
        [DataType(DataType.Url)]
        public string? ProfileImageUrl { get; set; }

        [Display(Name = "Aktif")]
        public bool IsActive { get; set; }

        [Display(Name = "E-posta Onaylandı")]
        public bool EmailConfirmed { get; set; }

        [Display(Name = "Telefon Numarası")]
        [Phone(ErrorMessage = "Geçerli bir telefon numarası girin.")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "İki Faktörlü Doğrulama")]
        public bool TwoFactorEnabled { get; set; }

        [Display(Name = "Hesap Kilitli")]
        public bool LockoutEnabled { get; set; }

        public DateTime RegistrationDate { get; set; }
        public DateTime? LastLoginDate { get; set; }

        public List<string> SelectedRoles { get; set; } = new List<string>();

        public List<RoleSelection> AvailableRoles { get; set; } = new List<RoleSelection>();

        // Kullanıcının kitap bilgileri
        public List<UserBook> UserBooks { get; set; } = new List<UserBook>();
        public int TotalBooks { get; set; }
        public int ReadCount { get; set; }
        public int CurrentlyReadingCount { get; set; }
        public int WantToReadCount { get; set; }
    }



    public class RoleSelection
    {
        public string Name { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }
}
