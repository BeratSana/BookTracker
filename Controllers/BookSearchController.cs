using BookTracker.Data;
using BookTracker.Models;
using BookTracker.Services;
using BookTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Controllers
{
    [Authorize]
    public class BookSearchController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly GoogleBooksService _googleBooksService;
        private readonly ILogger<BookSearchController> _logger;

        public BookSearchController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            GoogleBooksService googleBooksService,
            ILogger<BookSearchController> logger)
        {
            _context = context;
            _userManager = userManager;
            _googleBooksService = googleBooksService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new BookSearchViewModel());
        }

        [HttpGet]
        public async Task<IActionResult> Search(string query, int page = 1)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                ModelState.AddModelError(string.Empty, "Lütfen arama terimi girin.");
                return View("Index", new BookSearchViewModel());
            }

            const int pageSize = 20;
            var startIndex = (page - 1) * pageSize;

            try
            {
                var googleBooksResponse = await _googleBooksService.SearchBooksAsync(query, pageSize, startIndex);

                if (googleBooksResponse == null)
                {
                    ModelState.AddModelError(string.Empty, "Kitap araması sırasında bir hata oluştu. Lütfen daha sonra tekrar deneyin.");
                    return View("Index", new BookSearchViewModel { SearchQuery = query });
                }

                var userId = _userManager.GetUserId(User);
                var userBookIds = await _context.UserBooks
                    .Where(ub => ub.UserId == userId)
                    .Select(ub => ub.Book.GoogleBooksId)
                    .ToListAsync();

                var model = new BookSearchViewModel
                {
                    SearchQuery = query,
                    Books = googleBooksResponse.Items ?? new List<GoogleBookItem>(),
                    CurrentPage = page,
                    TotalItems = googleBooksResponse.TotalItems,
                    PageSize = pageSize,
                    UserLibraryBookIds = userBookIds
                };

                return View("Index", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error searching books with query: {query}");
                ModelState.AddModelError(string.Empty, "Arama sırasında beklenmeyen bir hata oluştu.");
                return View("Index", new BookSearchViewModel { SearchQuery = query });
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToLibrary(string googleBookId, ReadingStatus status = ReadingStatus.WantToRead)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(googleBookId))
                {
                    return Json(new { success = false, message = "Geçersiz kitap ID'si." });
                }

                var userId = _userManager.GetUserId(User);
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "Kullanıcı bilgisi bulunamadı." });
                }

                // Kitap zaten kütüphanede var mı kontrol et
                var existingUserBook = await _context.UserBooks
                    .Include(ub => ub.Book)
                    .FirstOrDefaultAsync(ub => ub.UserId == userId && ub.Book.GoogleBooksId == googleBookId);

                if (existingUserBook != null)
                {
                    return Json(new { success = false, message = "Bu kitap zaten kütüphanenizde mevcut." });
                }

                // Kitap sistemde var mı kontrol et
                var book = await _context.Books
                    .FirstOrDefaultAsync(b => b.GoogleBooksId == googleBookId);

                // Kitap yoksa Google Books API'den detayları al ve oluştur
                if (book == null)
                {
                    var googleBookItem = await _googleBooksService.GetBookDetailsAsync(googleBookId);
                    if (googleBookItem == null)
                    {
                        return Json(new { success = false, message = "Kitap bilgileri alınamadı." });
                    }

                    book = _googleBooksService.ConvertToBook(googleBookItem);
                    _context.Books.Add(book);
                    await _context.SaveChangesAsync();
                }

                // UserBook kaydını oluştur
                var userBook = new UserBook
                {
                    UserId = userId,
                    BookId = book.Id,
                    Status = status,
                    AddedDate = DateTime.UtcNow,
                    LastUpdated = DateTime.UtcNow
                };

                // Durum CurrentlyReading ise başlama tarihini set et
                if (status == ReadingStatus.CurrentlyReading)
                {
                    userBook.StartDate = DateTime.UtcNow;
                }
                // Durum Read ise hem başlama hem bitirme tarihini set et
                else if (status == ReadingStatus.Read)
                {
                    userBook.StartDate = DateTime.UtcNow;
                    userBook.FinishDate = DateTime.UtcNow;
                }

                _context.UserBooks.Add(userBook);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"User {userId} added book {book.Id} to library with status {status}");

                return Json(new { 
                    success = true, 
                    message = $"\"{book.Title}\" kitabı kütüphanenize eklendi.",
                    bookTitle = book.Title
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error adding book {googleBookId} to library for user");
                return Json(new { success = false, message = "Kitap eklenirken bir hata oluştu." });
            }
        }

        [HttpGet]
        public async Task<IActionResult> BookDetails(string googleBookId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(googleBookId))
                {
                    return BadRequest("Geçersiz kitap ID'si.");
                }

                var googleBookItem = await _googleBooksService.GetBookDetailsAsync(googleBookId);
                if (googleBookItem == null)
                {
                    return NotFound("Kitap bulunamadı.");
                }

                // Kullanıcının kütüphanesinde var mı kontrol et
                var userId = _userManager.GetUserId(User);
                var isInLibrary = false;
                
                if (!string.IsNullOrEmpty(userId))
                {
                    isInLibrary = await _context.UserBooks
                        .AnyAsync(ub => ub.UserId == userId && ub.Book.GoogleBooksId == googleBookId);
                }

                var model = new BookDetailsViewModel
                {
                    GoogleBookItem = googleBookItem,
                    IsInUserLibrary = isInLibrary
                };

                return PartialView("_BookDetailsModal", model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting book details for {googleBookId}");
                return StatusCode(500, "Kitap detayları yüklenirken bir hata oluştu.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Popular()
        {
            try
            {
                // Popüler kategoriler ve arama terimleri
                var popularQueries = new[]
                {
                    "bestseller",
                    "popular fiction",
                    "Turkish literature"
                };

                var allBooks = new List<GoogleBookItem>();

                foreach (var query in popularQueries)
                {
                    var response = await _googleBooksService.SearchBooksAsync(query, 10);
                    if (response?.Items != null)
                    {
                        allBooks.AddRange(response.Items);
                    }
                }

                // Kullanıcının kütüphanesindeki kitapları al
                var userId = _userManager.GetUserId(User);
                var userBookIds = await _context.UserBooks
                    .Where(ub => ub.UserId == userId)
                    .Select(ub => ub.Book.GoogleBooksId)
                    .ToListAsync();

                var model = new PopularBooksViewModel
                {
                    Books = allBooks.Take(30).ToList(),
                    UserLibraryBookIds = userBookIds
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading popular books");
                return View(new PopularBooksViewModel());
            }
        }
    }
}