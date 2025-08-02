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
    public class UsersController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger<UsersController> logger)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? search = null, int page = 1, bool? isActive = null)
        {
            const int pageSize = 20;

            var query = _userManager.Users.AsQueryable();

            // Arama filtresi
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => 
                    u.FirstName.Contains(search) ||
                    u.LastName.Contains(search) ||
                    u.Email!.Contains(search) ||
                    u.UserName!.Contains(search));
            }

            // Aktiflik filtresi
            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            // Toplam sayı
            var totalCount = await query.CountAsync();

            // Sayfalama
            var users = await query
                .OrderByDescending(u => u.RegistrationDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Her kullanıcı için roller ve kitap sayısını al
            var userViewModels = new List<AdminUserViewModel>();
            
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                var bookCount = await _context.UserBooks.CountAsync(ub => ub.UserId == user.Id);

                userViewModels.Add(new AdminUserViewModel
                {
                    User = user,
                    Roles = roles.ToList(),
                    BookCount = bookCount
                });
            }

            var model = new AdminUsersIndexViewModel
            {
                Users = userViewModels,
                SearchTerm = search,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                TotalCount = totalCount,
                IsActiveFilter = isActive
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            
            var userBooks = await _context.UserBooks
                .Include(ub => ub.Book)
                .Where(ub => ub.UserId == id)
                .OrderByDescending(ub => ub.AddedDate)
                .ToListAsync();

            var model = new AdminUserDetailsViewModel
            {
                User = user,
                Roles = roles.ToList(),
                UserBooks = userBooks,
                TotalBooks = userBooks.Count,
                ReadCount = userBooks.Count(ub => ub.Status == ReadingStatus.Read),
                CurrentlyReadingCount = userBooks.Count(ub => ub.Status == ReadingStatus.CurrentlyReading),
                WantToReadCount = userBooks.Count(ub => ub.Status == ReadingStatus.WantToRead),
                FavoriteCount = userBooks.Count(ub => ub.IsFavorite),
                ReadBooks = userBooks.Where(ub => ub.Status == ReadingStatus.Read).ToList(),
                CurrentlyReadingBooks = userBooks.Where(ub => ub.Status == ReadingStatus.CurrentlyReading).ToList(),
                WantToReadBooks = userBooks.Where(ub => ub.Status == ReadingStatus.WantToRead).ToList(),
                FavoriteBooks = userBooks.Where(ub => ub.IsFavorite).ToList(),
                AverageRating = userBooks.Where(ub => ub.Rating.HasValue).Any()
                    ? userBooks.Where(ub => ub.Rating.HasValue).Average(ub => ub.Rating!.Value)
                    : 0
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var roles = await _userManager.GetRolesAsync(user);
            var allRoles = await _roleManager.Roles.ToListAsync();

            // Kullanıcının kitaplarını al
            var userBooks = await _context.UserBooks
                .Include(ub => ub.Book)
                .Where(ub => ub.UserId == id)
                .ToListAsync();

            var model = new AdminEditUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                IsActive = user.IsActive,
                Biography = user.Biography,
                ProfileImageUrl = user.ProfileImageUrl,
                RegistrationDate = user.RegistrationDate,
                LastLoginDate = user.LastLoginDate,
                SelectedRoles = roles.ToList(),
                AvailableRoles = allRoles.Select(r => new RoleSelection 
                { 
                    Name = r.Name!, 
                    IsSelected = roles.Contains(r.Name!) 
                }).ToList(),
                UserBooks = userBooks,
                TotalBooks = userBooks.Count,
                ReadCount = userBooks.Count(ub => ub.Status == ReadingStatus.Read),
                CurrentlyReadingCount = userBooks.Count(ub => ub.Status == ReadingStatus.CurrentlyReading),
                WantToReadCount = userBooks.Count(ub => ub.Status == ReadingStatus.WantToRead)
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdminEditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var allRoles = await _roleManager.Roles.ToListAsync();
                model.AvailableRoles = allRoles.Select(r => new RoleSelection 
                { 
                    Name = r.Name!, 
                    IsSelected = false 
                }).ToList();
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            // Kullanıcı bilgilerini güncelle
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.UserName = model.Email; // Email ile UserName'i senkronize tut
            user.IsActive = model.IsActive;
            user.Biography = model.Biography;
            user.ProfileImageUrl = model.ProfileImageUrl;

            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
                var allRoles = await _roleManager.Roles.ToListAsync();
                model.AvailableRoles = allRoles.Select(r => new RoleSelection 
                { 
                    Name = r.Name!, 
                    IsSelected = false 
                }).ToList();
                return View(model);
            }

            // Rolleri güncelle - AvailableRoles'dan seçilenleri al
            var selectedRoles = model.AvailableRoles
                .Where(r => r.IsSelected)
                .Select(r => r.Name)
                .ToList();
                
            var currentRoles = await _userManager.GetRolesAsync(user);
            var rolesToRemove = currentRoles.Except(selectedRoles);
            var rolesToAdd = selectedRoles.Except(currentRoles);

            if (rolesToRemove.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
            }

            if (rolesToAdd.Any())
            {
                await _userManager.AddToRolesAsync(user, rolesToAdd);
            }

            TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} kullanıcısı başarıyla güncellendi.";
            _logger.LogInformation($"Admin updated user {user.Id}");

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return Json(new { success = false, message = "Geçersiz kullanıcı ID'si." });
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return Json(new { success = false, message = "Kullanıcı bulunamadı." });
            }

            // Kendi hesabını deaktive edemez
            var currentUserId = _userManager.GetUserId(User);
            if (user.Id == currentUserId)
            {
                return Json(new { success = false, message = "Kendi hesabınızı deaktive edemezsiniz." });
            }

            user.IsActive = !user.IsActive;
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                var status = user.IsActive ? "aktif" : "pasif";
                _logger.LogInformation($"Admin toggled user {user.Id} status to {status}");
                
                return Json(new { 
                    success = true, 
                    message = $"{user.FullName} kullanıcısı {status} duruma getirildi.",
                    isActive = user.IsActive
                });
            }

            return Json(new { success = false, message = "Kullanıcı durumu güncellenirken bir hata oluştu." });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["ErrorMessage"] = "Geçersiz kullanıcı ID'si.";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            // Ana admin hesabını koruma
            if (user.Email == "admin@booktracker.com")
            {
                TempData["ErrorMessage"] = "Ana admin hesabı silinemez.";
                return RedirectToAction(nameof(Index));
            }

            // Kendi hesabını silemez
            var currentUserId = _userManager.GetUserId(User);
            if (user.Id == currentUserId)
            {
                TempData["ErrorMessage"] = "Kendi hesabınızı silemezsiniz.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Kullanıcıya ait UserBook kayıtlarını sil
                var userBooks = _context.UserBooks.Where(ub => ub.UserId == user.Id);
                if (userBooks.Any())
                {
                    _context.UserBooks.RemoveRange(userBooks);
                    await _context.SaveChangesAsync();
                }

                // Kullanıcıyı tamamen sil (hard delete)
                var result = await _userManager.DeleteAsync(user);

                if (result.Succeeded)
                {
                    _logger.LogInformation($"Admin permanently deleted user {user.Id}: {user.FirstName} {user.LastName}");
                    TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} kullanıcısı ve tüm verileri başarıyla silindi.";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    foreach (var error in result.Errors)
                    {
                        _logger.LogError($"Error deleting user {user.Id}: {error.Description}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception while deleting user {user.Id}");
            }

            TempData["ErrorMessage"] = "Kullanıcı silinirken bir hata oluştu.";
            return RedirectToAction(nameof(Index));
        }
    }
}