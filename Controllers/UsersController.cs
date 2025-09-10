using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using CINEMAX.Models;

namespace CINEMAX.Controllers
{
    [Authorize]
    public class UsersController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        public UsersController(UserManager<AppUser> userManager) => _userManager = userManager;

        public IActionResult Index() => View(_userManager.Users.ToList());

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("", "Email y contraseña son obligatorios.");
                return View();
            }
            var user = new AppUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, password);
            if (result.Succeeded) return RedirectToAction(nameof(Index));
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View();
        }

        public async Task<IActionResult> Edit(string id)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u == null) return NotFound();
            return View(u);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, string email)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u == null) return NotFound();
            u.Email = email;
            u.UserName = email;
            var result = await _userManager.UpdateAsync(u);
            if (result.Succeeded) return RedirectToAction(nameof(Index));
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(u);
        }

        public async Task<IActionResult> Delete(string id)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u == null) return NotFound();
            return View(u);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var u = await _userManager.FindByIdAsync(id);
            if (u != null) await _userManager.DeleteAsync(u);
            return RedirectToAction(nameof(Index));
        }
    }
}
