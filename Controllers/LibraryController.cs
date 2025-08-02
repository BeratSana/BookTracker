using BookTracker.Data;
using BookTracker.Models;
using BookTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Controllers
{
    // Kullanıcı kütüphane yönetimi controller'ı
    [Authorize]
    public class LibraryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<LibraryController> _logger;

        public LibraryController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<LibraryController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        // Kullanıcının kitap listesini gösterir
        [HttpGet]
        public async Task<IActionResult> Index(string? status = null, int page = 1)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var query = _context.UserBooks
                .Include(ub => ub.Book)
                .Where(ub => ub.UserId == userId);

            // Durum filtresi
            if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReadingStatus>(status, out var statusEnum))
            {
                query = query.Where(ub => ub.Status == statusEnum);
            }

            // Sayfalama
            const int pageSize = 12;
            var totalCount = await query.CountAsync();
            var userBooks = await query
                .OrderByDescending(ub => ub.AddedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var model = new LibraryIndexViewModel
            {
                UserBooks = userBooks,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                TotalCount = totalCount,
                StatusFilter = status
            };

            return View(model);
        }

        // Kitap düzenleme sayfasını gösterir
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var userBook = await _context.UserBooks
                .Include(ub => ub.Book)
                .FirstOrDefaultAsync(ub => ub.Id == id && ub.UserId == userId);

            if (userBook == null)
            {
                TempData["ErrorMessage"] = "Kitap bulunamadı!";
                return RedirectToAction(nameof(Index));
            }

            var model = new EditUserBookViewModel
            {
                Id = userBook.Id,
                UserBookId = userBook.Id,
                Status = userBook.Status,
                Rating = userBook.Rating,
                IsFavorite = userBook.IsFavorite,
                Notes = userBook.Notes,
                StartDate = userBook.StartDate,
                FinishDate = userBook.FinishDate
            };

            ViewBag.BookTitle = userBook.Book.Title;
            ViewBag.BookAuthors = userBook.Book.Authors;
            ViewBag.BookThumbnail = userBook.Book.ThumbnailUrl;
            ViewBag.BookPublishedDate = userBook.Book.PublishedDate;
            ViewBag.BookPageCount = userBook.Book.PageCount;

            return View(model);
        }

        // Kullanıcı kitabını günceller
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var userBook = await _context.UserBooks
                    .Include(ub => ub.Book)
                    .FirstOrDefaultAsync(ub => ub.Id == model.UserBookId && ub.UserId == userId);

                if (userBook == null)
                {
                    TempData["ErrorMessage"] = "Kitap bulunamadı!";
                    return RedirectToAction(nameof(Index));
                }

                // Tarih validasyonu
                if (model.StartDate.HasValue && model.FinishDate.HasValue && model.StartDate > model.FinishDate)
                {
                    ModelState.AddModelError(string.Empty, "Başlama tarihi bitiş tarihinden önce olmalıdır.");
                    
                    ViewBag.BookTitle = userBook.Book.Title;
                    ViewBag.BookAuthors = userBook.Book.Authors;
                    ViewBag.BookThumbnail = userBook.Book.ThumbnailUrl;
                    ViewBag.BookPublishedDate = userBook.Book.PublishedDate;
                    ViewBag.BookPageCount = userBook.Book.PageCount;
                    
                    return View(model);
                }

                // UserBook güncelle
                userBook.Status = model.Status;
                userBook.Rating = model.Rating;
                userBook.IsFavorite = model.IsFavorite;
                userBook.Notes = model.Notes;
                userBook.StartDate = model.StartDate;
                userBook.FinishDate = model.FinishDate;
                userBook.LastUpdated = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} updated book {BookTitle}", userId, userBook.Book.Title);
                TempData["SuccessMessage"] = $"'{userBook.Book.Title}' başarıyla güncellendi!";
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user book {UserBookId} for user {UserId}", model.UserBookId, userId);
                ModelState.AddModelError(string.Empty, "Kitap güncellenirken bir hata oluştu.");
                return View(model);
            }
        }

        // Kitap durumunu AJAX ile günceller
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ReadingStatus status)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Kullanıcı girişi gerekli." });
            }

            try
            {
                var userBook = await _context.UserBooks
                    .Include(ub => ub.Book)
                    .FirstOrDefaultAsync(ub => ub.Id == id && ub.UserId == userId);

                if (userBook == null)
                {
                    return Json(new { success = false, message = "Kitap bulunamadı!" });
                }

                var oldStatus = userBook.Status;
                userBook.Status = status;
                userBook.LastUpdated = DateTime.UtcNow;

                // Otomatik tarih güncellemeleri
                if (status == ReadingStatus.CurrentlyReading && !userBook.StartDate.HasValue)
                {
                    userBook.StartDate = DateTime.Now;
                }
                else if (status == ReadingStatus.Read && !userBook.FinishDate.HasValue)
                {
                    userBook.FinishDate = DateTime.Now;
                    if (!userBook.StartDate.HasValue)
                    {
                        userBook.StartDate = DateTime.Now.AddDays(-7); // Varsayılan başlama tarihi
                    }
                }
                else if (status != ReadingStatus.Read)
                {
                    userBook.FinishDate = null; // Okudu dışında durumlar için bitiş tarihini temizle
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} updated book status from {OldStatus} to {NewStatus} for book {BookTitle}", 
                    userId, oldStatus, status, userBook.Book.Title);

                return Json(new { 
                    success = true, 
                    message = $"'{userBook.Book.Title}' durumu güncellendi!",
                    newStatus = status.GetDisplayName(),
                    statusClass = GetStatusBadgeClass(status),
                    statusIcon = GetStatusIcon(status)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book status {Status} for user book {UserBookId} and user {UserId}", 
                    status, id, userId);
                return Json(new { success = false, message = "Durum güncellenirken bir hata oluştu." });
            }
        }

        // Kullanıcı kitabını siler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var userBook = await _context.UserBooks
                    .Include(ub => ub.Book)
                    .FirstOrDefaultAsync(ub => ub.Id == id && ub.UserId == userId);

                if (userBook == null)
                {
                    TempData["ErrorMessage"] = "Kitap bulunamadı!";
                    return RedirectToAction(nameof(Index));
                }

                var bookTitle = userBook.Book.Title;
                _context.UserBooks.Remove(userBook);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} deleted book {BookTitle} from library", userId, bookTitle);
                TempData["SuccessMessage"] = $"'{bookTitle}' kütüphanenizden kaldırıldı!";
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user book {UserBookId} for user {UserId}", id, userId);
                TempData["ErrorMessage"] = "Kitap silinirken bir hata oluştu.";
                return RedirectToAction(nameof(Index));
            }
        }

        // Kullanıcı kitabının detaylarını gösterir
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var userBook = await _context.UserBooks
                .Include(ub => ub.Book)
                .FirstOrDefaultAsync(ub => ub.Id == id && ub.UserId == userId);

            if (userBook == null)
            {
                TempData["ErrorMessage"] = "Kitap bulunamadı!";
                return RedirectToAction(nameof(Index));
            }

            return View(userBook);
        }

        // Kullanıcının okuma istatistiklerini gösterir
        [HttpGet]
        public async Task<IActionResult> Statistics()
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var userBooks = await _context.UserBooks
                .Include(ub => ub.Book)
                .Where(ub => ub.UserId == userId)
                .ToListAsync();

            var user = await _userManager.GetUserAsync(User);
            
            var model = new LibraryStatisticsViewModel
            {
                TotalBooks = userBooks.Count,
                ReadBooks = userBooks.Count(ub => ub.Status == ReadingStatus.Read),
                CurrentlyReadingBooks = userBooks.Count(ub => ub.Status == ReadingStatus.CurrentlyReading),
                WantToReadBooks = userBooks.Count(ub => ub.Status == ReadingStatus.WantToRead),
                DidNotFinishBooks = userBooks.Count(ub => ub.Status == ReadingStatus.DidNotFinish),
                FavoriteBooks = userBooks.Count(ub => ub.IsFavorite),
                AverageRating = userBooks.Where(ub => ub.Rating.HasValue).Any() 
                    ? userBooks.Where(ub => ub.Rating.HasValue).Average(ub => ub.Rating!.Value) 
                    : 0,
                TotalPagesRead = userBooks.Where(ub => ub.Status == ReadingStatus.Read && ub.Book.PageCount.HasValue)
                                         .Sum(ub => ub.Book.PageCount!.Value),
                RecentlyAdded = userBooks.OrderByDescending(ub => ub.AddedDate).Take(5).ToList(),
                RecentlyFinished = userBooks.Where(ub => ub.Status == ReadingStatus.Read && ub.FinishDate.HasValue)
                                          .OrderByDescending(ub => ub.FinishDate).Take(5).ToList(),
                MemberSince = user?.RegistrationDate ?? DateTime.UtcNow,
                BooksReadThisYear = userBooks.Count(ub => ub.Status == ReadingStatus.Read && 
                                                   ub.FinishDate.HasValue && 
                                                   ub.FinishDate.Value.Year == DateTime.UtcNow.Year)
            };

            return View(model);
        }

        // Manuel kitap ekleme sayfasını gösterir
        [HttpGet]
        public IActionResult AddManual()
        {
            var model = new AddManualBookViewModel();
            return View(model);
        }

        // Manuel olarak eklenen kitabı kütüphaneye ekler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddManual(AddManualBookViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Ek validasyonlar
                var validationErrors = model.GetValidationErrors();
                if (validationErrors.Any())
                {
                    foreach (var error in validationErrors)
                    {
                        ModelState.AddModelError(string.Empty, error);
                    }
                    return View(model);
                }

                // Aynı kitap var mı kontrol et
                var existingBook = await _context.Books
                    .FirstOrDefaultAsync(b => 
                        b.Title.ToLower() == model.Title!.ToLower() && 
                        b.Authors.ToLower() == model.Authors!.ToLower());

                Book book;
                if (existingBook != null)
                {
                    book = existingBook;
                }
                else
                {
                    book = model.ToBook();
                    _context.Books.Add(book);
                    await _context.SaveChangesAsync();
                }

                // Kullanıcının bu kitabı var mı kontrol et
                var existingUserBook = await _context.UserBooks
                    .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.BookId == book.Id);

                if (existingUserBook != null)
                {
                    TempData["ErrorMessage"] = "Bu kitap zaten kütüphanenizde mevcut!";
                    return View(model);
                }

                var userBook = model.ToUserBook(userId, book.Id);
                _context.UserBooks.Add(userBook);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} manually added book {BookTitle} to library", userId, book.Title);
                TempData["SuccessMessage"] = $"'{book.Title}' başarıyla kütüphanenize eklendi!";
                
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding manual book for user {UserId}", userId);
                ModelState.AddModelError(string.Empty, "Kitap eklenirken bir hata oluştu.");
                return View(model);
            }
        }

        // Helper metotlar
        private string GetStatusBadgeClass(ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "bg-secondary",
                ReadingStatus.CurrentlyReading => "bg-warning text-dark",
                ReadingStatus.Read => "bg-success",
                ReadingStatus.DidNotFinish => "bg-danger",
                _ => "bg-secondary"
            };
        }

        private string GetStatusIcon(ReadingStatus status)
        {
            return status switch
            {
                ReadingStatus.WantToRead => "📚",
                ReadingStatus.CurrentlyReading => "📖", 
                ReadingStatus.Read => "✅",
                ReadingStatus.DidNotFinish => "❌",
                _ => "📚"
            };
        }
    }
}