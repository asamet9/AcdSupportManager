using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AcdSupportManager.Business.Interfaces;
using AcdSupportManager.Business.DTOs;

namespace AcdSupportManager.Web.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    // GET: Users
    public async Task<IActionResult> Index()
    {
        try
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching users");
            TempData["ErrorMessage"] = "Error occurred while loading users.";
            return View(new List<UserDto>());
        }
    }

    // GET: Users/Details/5
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching user details for ID: {UserId}", id);
            TempData["ErrorMessage"] = "Error occurred while loading user details.";
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: Users/Create
    public async Task<IActionResult> Create()
    {
        try
        {
            var model = new CreateUserDto();
            ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
            ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading create user page");
            TempData["ErrorMessage"] = "Error occurred while loading the page.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: Users/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserDto model)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
                ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
                return View(model);
            }

            var createdUser = await _userService.CreateUserAsync(model);
            TempData["SuccessMessage"] = $"User '{createdUser.FullName}' created successfully.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
            ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating user");
            TempData["ErrorMessage"] = "Error occurred while creating user.";
            ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
            ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
            return View(model);
        }
    }

    // GET: Users/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            var model = new UpdateUserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.Role,
                IsActive = user.IsActive,
                Theme = user.Theme
            };

            ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
            ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while loading edit user page for ID: {UserId}", id);
            TempData["ErrorMessage"] = "Error occurred while loading the page.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: Users/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateUserDto model)
    {
        if (id != model.Id)
        {
            TempData["ErrorMessage"] = "Invalid user ID.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            if (!ModelState.IsValid)
            {
                ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
                ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
                return View(model);
            }

            var success = await _userService.UpdateUserAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "User updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to update user.";
                ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
                ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
                return View(model);
            }
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
            ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
            ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating user with ID: {UserId}", id);
            TempData["ErrorMessage"] = "Error occurred while updating user.";
            ViewBag.AvailableRoles = await _userService.GetAvailableRolesAsync();
            ViewBag.AvailableThemes = await _userService.GetAvailableThemesAsync();
            return View(model);
        }
    }

    // POST: Users/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Index));
            }

            var success = await _userService.DeleteUserAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"User '{user.FullName}' deactivated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to deactivate user.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting user with ID: {UserId}", id);
            TempData["ErrorMessage"] = "Error occurred while deleting user.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: Users/Activate/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Activate(int id)
    {
        try
        {
            var success = await _userService.ActivateUserAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "User activated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to activate user.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while activating user with ID: {UserId}", id);
            TempData["ErrorMessage"] = "Error occurred while activating user.";
            return RedirectToAction(nameof(Index));
        }
    }

    // POST: Users/Deactivate/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(int id)
    {
        try
        {
            var success = await _userService.DeactivateUserAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "User deactivated successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to deactivate user.";
            }

            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deactivating user with ID: {UserId}", id);
            TempData["ErrorMessage"] = "Error occurred while deactivating user.";
            return RedirectToAction(nameof(Index));
        }
    }

    // GET: Users/CheckUsername
    [HttpGet]
    public async Task<IActionResult> CheckUsername(string username, int? excludeUserId = null)
    {
        try
        {
            var isAvailable = await _userService.IsUsernameAvailableAsync(username, excludeUserId);
            return Json(isAvailable);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while checking username availability");
            return Json(false);
        }
    }

    // GET: Users/CheckEmail
    [HttpGet]
    public async Task<IActionResult> CheckEmail(string email, int? excludeUserId = null)
    {
        try
        {
            var isAvailable = await _userService.IsEmailAvailableAsync(email, excludeUserId);
            return Json(isAvailable);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while checking email availability");
            return Json(false);
        }
    }

    // POST: Users/UpdateRole
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRole(int userId, string newRole)
    {
        try
        {
            // Get current user
            var user = await _userService.GetUserByIdAsync(userId);
            if (user == null)
            {
                return Json(new { success = false, message = "User not found." });
            }

            // Validate role
            var availableRoles = await _userService.GetAvailableRolesAsync();
            if (!availableRoles.Contains(newRole))
            {
                return Json(new { success = false, message = "Invalid role." });
            }

            // Create update DTO with only role change
            var updateDto = new UpdateUserDto
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                FullName = user.FullName,
                Role = newRole,
                IsActive = user.IsActive,
                Theme = user.Theme
            };

            // Update user
            var success = await _userService.UpdateUserAsync(updateDto);
            if (success)
            {
                return Json(new { success = true, message = $"User role updated to {newRole} successfully." });
            }
            else
            {
                return Json(new { success = false, message = "Failed to update user role." });
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while updating user role for ID: {UserId}", userId);
            return Json(new { success = false, message = "Error occurred while updating user role." });
        }
    }
} 