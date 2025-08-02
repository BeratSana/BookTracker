using BookTracker.Data;
using BookTracker.Models;
using BookTracker.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookTracker.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            ILogger<AdminController> logger)
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                // Sistem geneli istatistikler
                var totalUsers = await _userManager.Users.CountAsync();
                var activeUsers = await _userManager.Users.CountAsync(u => u.IsActive);
                var totalBooks = await _context.Books.CountAsync();
                var totalUserBooks = await _context.UserBooks.CountAsync();

                // Son 30 gündeki kayıtlar
                var last30Days = DateTime.UtcNow.AddDays(-30);
                var newUsersLast30Days = await _userManager.Users
                    .CountAsync(u => u.RegistrationDate >= last30Days);
                var newBooksLast30Days = await _context.Books
                    .CountAsync(b => b.CreatedAt >= last30Days);

                // En popüler kitaplar (en çok eklenen)
                var popularBooks = await _context.Books
                    .Include(b => b.UserBooks)
                    .Select(b => new
                    {
                        Book = b,
                        UserCount = b.UserBooks.Count
                    })
                    .Where(x => x.UserCount > 0)
                    .OrderByDescending(x => x.UserCount)
                    .Take(10)
                    .ToListAsync();

                // En aktif kullanıcılar (en çok kitap ekleyen)
                var activeUsersStats = await _context.UserBooks
                    .Include(ub => ub.User)
                    .GroupBy(ub => ub.UserId)
                    .Select(g => new
                    {
                        User = g.First().User,
                        BookCount = g.Count()
                    })
                    .OrderByDescending(x => x.BookCount)
                    .Take(10)
                    .ToListAsync();

                // Son aktiviteler
                var recentActivities = await _context.UserBooks
                    .Include(ub => ub.User)
                    .Include(ub => ub.Book)
                    .OrderByDescending(ub => ub.AddedDate)
                    .Take(20)
                    .ToListAsync();

                // Son kullanıcılar
                var recentUsers = await _userManager.Users
                    .OrderByDescending(u => u.RegistrationDate)
                    .Take(5)
                    .ToListAsync();

                // Son kitaplar
                var recentBooks = await _context.Books
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(5)
                    .ToListAsync();

                var model = new AdminDashboardViewModel
                {
                    TotalUsers = totalUsers,
                    ActiveUsers = activeUsers,
                    InactiveUsers = totalUsers - activeUsers,
                    TotalBooks = totalBooks,
                    TotalUserBooks = totalUserBooks,
                    NewUsersLast30Days = newUsersLast30Days,
                    NewBooksLast30Days = newBooksLast30Days,
                    PopularBooks = popularBooks.Select(x => new PopularBookViewModel
                    {
                        Book = x.Book,
                        UserCount = x.UserCount
                    }).ToList(),
                    ActiveUsersStats = activeUsersStats.Select(x => new ActiveUserViewModel
                    {
                        User = x.User,
                        BookCount = x.BookCount
                    }).ToList(),
                    RecentActivities = recentActivities,
                    RecentUsers = recentUsers,
                    RecentBooks = recentBooks
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading admin dashboard");
                return View(new AdminDashboardViewModel());
            }
        }
    }
}