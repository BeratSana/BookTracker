using BookTracker.Data;
using BookTracker.Models;
using BookTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BooksController> _logger;

        public BooksController(
            ApplicationDbContext context,
            ILogger<BooksController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search = null, int page = 1, string sortBy = "newest")
        {
            const int pageSize = 20;

            var query = _context.Books
                .Include(b => b.UserBooks)
                .AsQueryable();

            // Arama filtresi
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b => 
                    b.Title.Contains(search) ||
                    b.Authors.Contains(search) ||
                    b.Categories.Contains(search));
            }

            // Sıralama
            query = sortBy switch
            {
                "title" => query.OrderBy(b => b.Title),
                "author" => query.OrderBy(b => b.Authors),
                "popular" => query.OrderByDescending(b => b.UserBooks.Count),
                "oldest" => query.OrderBy(b => b.CreatedAt),
                _ => query.OrderByDescending(b => b.CreatedAt) // newest (default)
            };

            // Toplam sayı
            var totalCount = await query.CountAsync();

            // Sayfalama
            var books = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new AdminBookViewModel
                {
                    Book = b,
                    UserCount = b.UserBooks.Count,
                    ReadCount = b.UserBooks.Count(ub => ub.Status == ReadingStatus.Read),
                    CurrentlyReadingCount = b.UserBooks.Count(ub => ub.Status == ReadingStatus.CurrentlyReading),
                    WantToReadCount = b.UserBooks.Count(ub => ub.Status == ReadingStatus.WantToRead),
                    AverageRating = b.UserBooks.Where(ub => ub.Rating.HasValue).Any()
                        ? b.UserBooks.Where(ub => ub.Rating.HasValue).Average(ub => ub.Rating!.Value)
                        : 0
                })
                .ToListAsync();

            var model = new AdminBooksIndexViewModel
            {
                Books = books,
                SearchTerm = search,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                TotalCount = totalCount,
                SortBy = sortBy
            };

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.UserBooks)
                    .ThenInclude(ub => ub.User)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            var model = new AdminBookDetailsViewModel
            {
                Book = book,
                UserBooks = book.UserBooks.ToList(),
                TotalUsers = book.UserBooks.Count,
                ReadCount = book.UserBooks.Count(ub => ub.Status == ReadingStatus.Read),
                CurrentlyReadingCount = book.UserBooks.Count(ub => ub.Status == ReadingStatus.CurrentlyReading),
                WantToReadCount = book.UserBooks.Count(ub => ub.Status == ReadingStatus.WantToRead),
                DidNotFinishCount = book.UserBooks.Count(ub => ub.Status == ReadingStatus.DidNotFinish),
                FavoriteCount = book.UserBooks.Count(ub => ub.IsFavorite),
                AverageRating = book.UserBooks.Where(ub => ub.Rating.HasValue).Any()
                    ? book.UserBooks.Where(ub => ub.Rating.HasValue).Average(ub => ub.Rating!.Value)
                    : 0,
                RatingDistribution = book.UserBooks.Where(ub => ub.Rating.HasValue)
                    .GroupBy(ub => ub.Rating!.Value)
                    .ToDictionary(g => g.Key, g => g.Count())
            };

            return View(model);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            var model = new AdminEditBookViewModel
            {
                Id = book.Id,
                GoogleBooksId = book.GoogleBooksId,
                Title = book.Title,
                Authors = book.Authors,
                Description = book.Description,
                ThumbnailUrl = book.ThumbnailUrl,
                PublishedDate = book.PublishedDate,
                PageCount = book.PageCount,
                Categories = book.Categories,
                Language = book.Language,
                ISBN10 = book.ISBN10,
                ISBN13 = book.ISBN13
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdminEditBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var book = await _context.Books.FindAsync(model.Id);
            if (book == null)
            {
                return NotFound();
            }

            // Kitap bilgilerini güncelle
            book.Title = model.Title;
            book.Authors = model.Authors;
            book.Description = model.Description;
            book.ThumbnailUrl = model.ThumbnailUrl;
            book.PublishedDate = model.PublishedDate;
            book.PageCount = model.PageCount;
            book.Categories = model.Categories;
            book.Language = model.Language;
            book.ISBN10 = model.ISBN10;
            book.ISBN13 = model.ISBN13;

            try
            {
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"\"{book.Title}\" kitabı başarıyla güncellendi.";
                _logger.LogInformation($"Admin updated book {book.Id}");
                
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error updating book {model.Id}");
                ModelState.AddModelError(string.Empty, "Kitap güncellenirken bir hata oluştu.");
                return View(model);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var book = await _context.Books
                    .Include(b => b.UserBooks)
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (book == null)
                {
                    return Json(new { success = false, message = "Kitap bulunamadı." });
                }

                // Kullanıcı kitap ilişkilerini kontrol et
                if (book.UserBooks.Any())
                {
                    return Json(new { 
                        success = false, 
                        message = $"Bu kitap {book.UserBooks.Count} kullanıcı tarafından kullanılmaktadır. Silmek için önce tüm kullanıcı ilişkilerini kaldırın."
                    });
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Admin deleted book {book.Id}: {book.Title}");
                
                return Json(new { 
                    success = true, 
                    message = $"\"{book.Title}\" kitabı başarıyla silindi."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting book {id}");
                return Json(new { success = false, message = "Kitap silinirken bir hata oluştu." });
            }
        }


        [HttpGet]
        public async Task<IActionResult> Statistics()
        {
            try
            {
                var totalBooks = await _context.Books.CountAsync();
                var booksWithUsers = await _context.Books.CountAsync(b => b.UserBooks.Any());
                var booksWithoutUsers = totalBooks - booksWithUsers;

                // En popüler kitaplar
                var popularBooks = await _context.Books
                    .Include(b => b.UserBooks)
                    .Where(b => b.UserBooks.Any())
                    .Select(b => new
                    {
                        Book = b,
                        UserCount = b.UserBooks.Count,
                        AverageRating = b.UserBooks.Where(ub => ub.Rating.HasValue).Any()
                            ? b.UserBooks.Where(ub => ub.Rating.HasValue).Average(ub => ub.Rating!.Value)
                            : 0
                    })
                    .OrderByDescending(x => x.UserCount)
                    .Take(10)
                    .ToListAsync();

                // En yüksek puanlı kitaplar
                var topRatedBooks = await _context.Books
                    .Include(b => b.UserBooks)
                    .Where(b => b.UserBooks.Any(ub => ub.Rating.HasValue))
                    .Select(b => new
                    {
                        Book = b,
                        UserCount = b.UserBooks.Count,
                        AverageRating = b.UserBooks.Where(ub => ub.Rating.HasValue).Average(ub => ub.Rating!.Value),
                        RatingCount = b.UserBooks.Count(ub => ub.Rating.HasValue)
                    })
                    .Where(x => x.RatingCount >= 3) // En az 3 puanı olmalı
                    .OrderByDescending(x => x.AverageRating)
                    .Take(10)
                    .ToListAsync();

                // Kategori istatistikleri - memory'de işleme alıyoruz
                var allCategories = await _context.Books
                    .Where(b => !string.IsNullOrEmpty(b.Categories))
                    .Select(b => b.Categories)
                    .ToListAsync();

                var categoryStats = allCategories
                    .SelectMany(categories => categories.Split(','))
                    .Where(c => !string.IsNullOrWhiteSpace(c))
                    .GroupBy(c => c.Trim())
                    .Select(g => new
                    {
                        Category = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .Take(15)
                    .ToList();

                // Calculate additional statistics
                var totalReaders = await _context.UserBooks
                    .Select(ub => ub.UserId)
                    .Distinct()
                    .CountAsync();

                var overallRating = await _context.UserBooks
                    .Where(ub => ub.Rating.HasValue)
                    .AverageAsync(ub => (double?)ub.Rating) ?? 0.0;

                var model = new AdminBooksStatisticsViewModel
                {
                    TotalBooks = totalBooks,
                    TotalReaders = totalReaders,
                    AverageRating = overallRating,
                    TotalCategories = categoryStats.Count,
                    PopularBooks = popularBooks.Select(x => new BookStatistic
                    {
                        Title = x.Book.Title,
                        Authors = x.Book.Authors ?? string.Empty,
                        ThumbnailUrl = x.Book.ThumbnailUrl,
                        UserCount = x.UserCount,
                        AverageRating = x.AverageRating
                    }).ToList(),
                    TopRatedBooks = topRatedBooks.Select(x => new BookStatistic
                    {
                        Title = x.Book.Title,
                        Authors = x.Book.Authors ?? string.Empty,
                        ThumbnailUrl = x.Book.ThumbnailUrl,
                        UserCount = x.UserCount,
                        AverageRating = x.AverageRating,
                        RatingCount = x.RatingCount
                    }).ToList(),
                    CategoryStatistics = categoryStats.ToDictionary(x => x.Category, x => x.Count)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading book statistics");
                return View(new AdminBooksStatisticsViewModel());
            }
        }
    }
}