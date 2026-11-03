
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using FlorMoon.Services.Interfaces;
using FlorMoon.Models;

namespace FlorMoon.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;
        private readonly SignInManager<IdentityUser> _signInManager;

        public ProfileController(
            IUserService userService,
            SignInManager<IdentityUser> signInManager)
        {
            _userService = userService;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return BuildProfileView();
        }

        public IActionResult Profile()
        {
            return BuildProfileView();
        }

        private IActionResult BuildProfileView()
        {
            var customUser = _userService.GetCurrentUser();

            if (customUser == null)
            {
                customUser = new User
                {
                    Email = User.Identity?.Name ?? "No email found",
                    ProfilePicturePath = "/images/default-avatar.png"
                };
            }

            if (string.IsNullOrEmpty(customUser.ProfilePicturePath))
            {
                customUser.ProfilePicturePath =
                    "/images/default-avatar.png";
            }

            return View("Profile", customUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(
            User model,
            IFormFile? profilePicture)
        {
            ModelState.Remove("Password");
            ModelState.Remove("ProfilePicturePath");
            ModelState.Remove("Email");

            if (!ModelState.IsValid)
            {
                return View("Profile", model);
            }

            var currentUser = _userService.GetCurrentUser();

            if (currentUser == null)
            {
                return NotFound();
            }

            currentUser.FirstName = model.FirstName;
            currentUser.LastName = model.LastName;
            currentUser.PhoneNumber = model.PhoneNumber;
            currentUser.Address = model.Address ?? "";

            _userService.UpdateUser(currentUser, profilePicture);

            TempData["ProfileSuccess"] =
                "Your profile has been updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChangePassword(
            int userId,
            string currentPassword,
            string newPassword,
            string confirmPassword)
        {
            var currentUser = _userService.GetCurrentUser();

            if (currentUser == null)
            {
                TempData["ProfileError"] =
                    "Please fill in your account information details first.";

                return RedirectToAction(nameof(Index));
            }

            if (currentUser.UserID != userId)
            {
                return Forbid();
            }

            var user = _userService.GetUserById(userId);

            if (user == null)
            {
                return NotFound();
            }

            if (user.Password != currentPassword)
            {
                TempData["ProfileError"] =
                    "The current password is incorrect.";

                return RedirectToAction(nameof(Index));
            }

            if (newPassword != confirmPassword)
            {
                TempData["ProfileError"] =
                    "The new password and confirmation password do not match.";

                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                user.Password = newPassword;

                _userService.UpdateUser(user, null);

                TempData["PasswordSuccess"] =
                    "Password updated successfully!";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction("Index", "Home");
        }
    }
}
