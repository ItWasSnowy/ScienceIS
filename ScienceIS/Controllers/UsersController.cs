using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ScienceIS.Models.Auth;
using ScienceIS.Models.ViewModels;

namespace ScienceIS.Controllers
{
    [Authorize(Roles = AppRoles.Manager)]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var currentUserId = _userManager.GetUserId(User);
            var users = _userManager.Users.OrderBy(u => u.FullName).ToList();
            var items = new List<UserManagementItemViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                items.Add(new UserManagementItemViewModel
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? AppRoles.User,
                    IsCurrentUser = user.Id == currentUserId
                });
            }

            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateRole(UserRoleUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные для изменения роли";
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null)
            {
                TempData["Error"] = "Пользователь не найден";
                return RedirectToAction(nameof(Index));
            }

            if (_userManager.GetUserId(User) == user.Id)
            {
                TempData["Error"] = "Нельзя изменить собственную роль";
                return RedirectToAction(nameof(Index));
            }

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Any())
            {
                await _userManager.RemoveFromRolesAsync(user, roles);
            }

            await _userManager.AddToRoleAsync(user, model.Role);
            TempData["Success"] = "Роль пользователя обновлена";
            return RedirectToAction(nameof(Index));
        }
    }
}
