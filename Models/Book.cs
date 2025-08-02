using System.ComponentModel.DataAnnotations;

namespace BookTracker.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string GoogleBooksId { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string Authors { get; set; } = string.Empty;

        [StringLength(5000)]
        public string Description { get; set; } = string.Empty;

        [StringLength(1000)]
        public string ThumbnailUrl { get; set; } = string.Empty;

        [StringLength(50)]
        public string PublishedDate { get; set; } = string.Empty;

        public int? PageCount { get; set; }

        [StringLength(500)]
        public string Categories { get; set; } = string.Empty;

        [StringLength(10)]
        public string Language { get; set; } = string.Empty;

        [StringLength(20)]
        public string ISBN10 { get; set; } = string.Empty;

        [StringLength(20)]
        public string ISBN13 { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<UserBook> UserBooks { get; set; } = new List<UserBook>();
    }
}
