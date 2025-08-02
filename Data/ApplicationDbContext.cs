using BookTracker.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSet'ler - Veritabanı tabloları

        public DbSet<Book> Books { get; set; }

        public DbSet<UserBook> UserBooks { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Identity tablolarını yapılandır
            base.OnModelCreating(builder);

            // Book entity yapılandırması
            builder.Entity<Book>(entity =>
            {
                // Primary key
                entity.HasKey(b => b.Id);

                // Google Books ID'si unique olmalı
                entity.HasIndex(b => b.GoogleBooksId)
                      .IsUnique()
                      .HasDatabaseName("IX_Books_GoogleBooksId");

                // Title indexi (arama performansı için)
                entity.HasIndex(b => b.Title)
                      .HasDatabaseName("IX_Books_Title");

                // Authors indexi (arama performansı için)
                entity.HasIndex(b => b.Authors)
                      .HasDatabaseName("IX_Books_Authors");

                // CreatedAt indexi (sıralama performansı için)
                entity.HasIndex(b => b.CreatedAt)
                      .HasDatabaseName("IX_Books_CreatedAt");

                // Varsayılan değerler
                entity.Property(b => b.CreatedAt)
                      .HasDefaultValueSql("datetime('now')");
            });

            // UserBook entity yapılandırması
            builder.Entity<UserBook>(entity =>
            {
                // Primary key
                entity.HasKey(ub => ub.Id);

                // Composite unique index - Bir kullanıcı aynı kitabı sadece bir kez ekleyebilir
                entity.HasIndex(ub => new { ub.UserId, ub.BookId })
                      .IsUnique()
                      .HasDatabaseName("IX_UserBooks_UserId_BookId");

                // Status indexi (filtreleme performansı için)
                entity.HasIndex(ub => ub.Status)
                      .HasDatabaseName("IX_UserBooks_Status");

                // AddedDate indexi (sıralama performansı için)
                entity.HasIndex(ub => ub.AddedDate)
                      .HasDatabaseName("IX_UserBooks_AddedDate");

                // Rating indexi (filtreleme performansı için)
                entity.HasIndex(ub => ub.Rating)
                      .HasDatabaseName("IX_UserBooks_Rating");

                // IsFavorite indexi (filtreleme performansı için)
                entity.HasIndex(ub => ub.IsFavorite)
                      .HasDatabaseName("IX_UserBooks_IsFavorite");

                // Foreign key relationships
                entity.HasOne(ub => ub.User)
                      .WithMany(u => u.UserBooks)
                      .HasForeignKey(ub => ub.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ub => ub.Book)
                      .WithMany(b => b.UserBooks)
                      .HasForeignKey(ub => ub.BookId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Varsayılan değerler
                entity.Property(ub => ub.AddedDate)
                      .HasDefaultValueSql("datetime('now')");

                entity.Property(ub => ub.LastUpdated)
                      .HasDefaultValueSql("datetime('now')");

                entity.Property(ub => ub.IsFavorite)
                      .HasDefaultValue(false);

                // Rating validation handled by model annotations
            });

            // ApplicationUser ek yapılandırması
            builder.Entity<ApplicationUser>(entity =>
            {
                // FirstName ve LastName indexi (arama performansı için)
                entity.HasIndex(u => new { u.FirstName, u.LastName })
                      .HasDatabaseName("IX_Users_FirstName_LastName");

                // Email indexi (zaten Identity'de var ama açık hale getirelim)
                entity.HasIndex(u => u.Email)
                      .IsUnique()
                      .HasDatabaseName("IX_Users_Email");

                // IsActive indexi (filtreleme performansı için)
                entity.HasIndex(u => u.IsActive)
                      .HasDatabaseName("IX_Users_IsActive");

                // RegistrationDate indexi (sıralama performansı için)
                entity.HasIndex(u => u.RegistrationDate)
                      .HasDatabaseName("IX_Users_RegistrationDate");

                // Varsayılan değerler
                entity.Property(u => u.RegistrationDate)
                      .HasDefaultValueSql("datetime('now')");

                entity.Property(u => u.IsActive)
                      .HasDefaultValue(true);
            });

            // Tablo isimlerini özelleştir (opsiyonel)
            builder.Entity<Book>().ToTable("Books");
            builder.Entity<UserBook>().ToTable("UserBooks");
        }

        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void UpdateTimestamps()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Modified && e.Entity is UserBook);

            foreach (var entry in entries)
            {
                if (entry.Entity is UserBook userBook)
                {
                    userBook.LastUpdated = DateTime.UtcNow;
                }
            }
        }
    }
}
