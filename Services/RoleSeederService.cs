using BookTracker.Models;
using Microsoft.AspNetCore.Identity;

namespace BookTracker.Services
{
    public class RoleSeederService
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RoleSeederService> _logger;

        public RoleSeederService(
            RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger<RoleSeederService> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task SeedAsync()
        {
            try
            {
                // Rolleri oluştur
                await CreateRolesAsync();
                
                // Varsayılan admin kullanıcısını oluştur
                await CreateDefaultAdminAsync();
                
                // Demo kullanıcısını oluştur
                await CreateDemoUserAsync();
                
                _logger.LogInformation("Role seeding completed successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding roles and users.");
                throw;
            }
        }


        private async Task CreateRolesAsync()
        {
            string[] roleNames = { "Admin", "User" };

            foreach (var roleName in roleNames)
            {
                if (!await _roleManager.RoleExistsAsync(roleName))
                {
                    var role = new IdentityRole(roleName);
                    var result = await _roleManager.CreateAsync(role);
                    
                    if (result.Succeeded)
                    {
                        _logger.LogInformation($"Role '{roleName}' created successfully.");
                    }
                    else
                    {
                        _logger.LogError($"Failed to create role '{roleName}'. Errors: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                    }
                }
                else
                {
                    _logger.LogInformation($"Role '{roleName}' already exists.");
                }
            }
        }


        private async Task CreateDefaultAdminAsync()
        {
            const string adminEmail = "admin@booktracker.com";
            const string adminPassword = "Admin123!";

            var adminUser = await _userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FirstName = "Admin",
                    LastName = "User",
                    EmailConfirmed = true,
                    IsActive = true,
                    RegistrationDate = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(adminUser, adminPassword);
                
                if (result.Succeeded)
                {
                    // Admin rolünü kullanıcıya ata
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                    _logger.LogInformation($"Default admin user created successfully with email: {adminEmail}");
                }
                else
                {
                    _logger.LogError($"Failed to create default admin user. Errors: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                _logger.LogInformation("Default admin user already exists.");
                
                // Admin rolünün atanmış olduğundan emin ol
                if (!await _userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                    _logger.LogInformation("Admin role assigned to existing admin user.");
                }
            }
        }

        private async Task CreateDemoUserAsync()
        {
            const string demoEmail = "demo@booktracker.com";
            const string demoPassword = "Demo123!";

            var demoUser = await _userManager.FindByEmailAsync(demoEmail);
            
            if (demoUser == null)
            {
                demoUser = new ApplicationUser
                {
                    UserName = demoEmail,
                    Email = demoEmail,
                    FirstName = "Demo",
                    LastName = "Kullanıcı",
                    Biography = "BookTracker demo hesabıdır. Bu hesap ile tüm özellikleri test edebilirsiniz.",
                    EmailConfirmed = true,
                    IsActive = true,
                    RegistrationDate = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(demoUser, demoPassword);
                
                if (result.Succeeded)
                {
                    // User rolünü kullanıcıya ata
                    await _userManager.AddToRoleAsync(demoUser, "User");
                    _logger.LogInformation($"Demo user created successfully with email: {demoEmail}");
                }
                else
                {
                    _logger.LogError($"Failed to create demo user. Errors: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
            else
            {
                _logger.LogInformation("Demo user already exists.");
                
                // User rolünün atanmış olduğundan emin ol
                if (!await _userManager.IsInRoleAsync(demoUser, "User"))
                {
                    await _userManager.AddToRoleAsync(demoUser, "User");
                    _logger.LogInformation("User role assigned to existing demo user.");
                }
            }
        }
    }
}