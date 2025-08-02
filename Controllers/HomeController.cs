using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using BookTracker.Models;
using BookTracker.Data;
using BookTracker.ViewModels;

namespace BookTracker.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public HomeController(
        ILogger<HomeController> logger,
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var model = new HomeIndexViewModel();

        // Kullanıcı giriş yapmışsa kişiselleştirilmiş içerik göster
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = _userManager.GetUserId(User);
            
            if (!string.IsNullOrEmpty(userId))
            {
                // Son eklenen kitaplar
                model.RecentlyAddedBooks = await _context.UserBooks
                    .Include(ub => ub.Book)
                    .Where(ub => ub.UserId == userId)
                    .OrderByDescending(ub => ub.AddedDate)
                    .Take(6)
                    .ToListAsync();

                // Şu anda okuduğu kitaplar
                model.CurrentlyReadingBooks = await _context.UserBooks
                    .Include(ub => ub.Book)
                    .Where(ub => ub.UserId == userId && ub.Status == ReadingStatus.CurrentlyReading)
                    .OrderByDescending(ub => ub.LastUpdated)
                    .Take(4)
                    .ToListAsync();

                // Temel istatistikler
                var allUserBooks = await _context.UserBooks
                    .Where(ub => ub.UserId == userId)
                    .ToListAsync();

                model.TotalBooks = allUserBooks.Count;
                model.ReadBooks = allUserBooks.Count(ub => ub.Status == ReadingStatus.Read);
                model.CurrentlyReadingCount = allUserBooks.Count(ub => ub.Status == ReadingStatus.CurrentlyReading);
                model.WantToReadCount = allUserBooks.Count(ub => ub.Status == ReadingStatus.WantToRead);
            }
        }

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
