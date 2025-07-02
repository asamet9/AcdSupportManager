using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Web.Controllers;

[Authorize]
public class ProfileController : Controller
{
    private readonly IUserService _userService;
    private readonly ILogger<ProfileController> _logger;

    public ProfileController(IUserService userService, ILogger<ProfileController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // GET: Profile
    public async Task<IActionResult> Index()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index", "Home");
            }

            var profile = await _userService.GetUserProfileAsync(userId);
            if (profile == null)
            {
                TempData["ErrorMessage"] = "Profile not found.";
                return RedirectToAction("Index", "Home");
            }

            return View(profile);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading user profile");
            TempData["ErrorMessage"] = "Error occurred while loading profile.";
            return RedirectToAction("Index", "Home");
        }
    }

    // GET: Profile/Settings
    public async Task<IActionResult> Settings()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index", "Home");
            }

            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
            ViewBag.CurrentTheme = user.Theme;

            var model = new SettingsDto
            {
                UserId = userId,
                Theme = user.Theme,
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName
            };

            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading user settings");
            TempData["ErrorMessage"] = "Error occurred while loading settings.";
            return RedirectToAction("Index", "Home");
        }
    }

    // POST: Profile/UpdateTheme
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateTheme(string theme)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Json(new { success = false, message = "User not found." });
            }

            var availableThemes = await _userService.GetAvailableThemesAsync();
            if (!availableThemes.Contains(theme))
            {
                return Json(new { success = false, message = "Invalid theme selected." });
            }

            var success = await _userService.UpdateThemeAsync(userId, theme);
            if (success)
            {
                return Json(new { success = true, message = "Theme updated successfully." });
            }
            else
            {
                return Json(new { success = false, message = "Failed to update theme." });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating theme");
            return Json(new { success = false, message = "Error occurred while updating theme." });
        }
    }

    // POST: Profile/ChangePassword
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto model)
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Settings));
            }

            model.UserId = userId;

            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please check your input and try again.";
                return RedirectToAction(nameof(Settings));
            }

            var success = await _userService.ChangePasswordAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Password changed successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change password.";
            }

            return RedirectToAction(nameof(Settings));
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
            return RedirectToAction(nameof(Settings));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while changing password");
            TempData["ErrorMessage"] = "Error occurred while changing password.";
            return RedirectToAction(nameof(Settings));
        }
    }

    // GET: Profile/GetUserTheme
    [HttpGet]
    public async Task<IActionResult> GetUserTheme()
    {
        try
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                return Json(new { theme = "default" });
            }

            var user = await _userService.GetUserByIdAsync(userId);
            return Json(new { theme = user?.Theme ?? "default" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while getting user theme");
            return Json(new { theme = "default" });
        }
    }
}

// DTO for Settings page
public class SettingsDto
{
    public int UserId { get; set; }
    public string Theme { get; set; } = "default";
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
} 