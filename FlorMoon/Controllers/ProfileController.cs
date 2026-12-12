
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
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IOrderService _orderService;

        public ProfileController(
            IUserService userService,
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            IOrderService orderService)
        {
            _userService = userService;
            _signInManager = signInManager;
            _userManager = userManager;
            _orderService = orderService;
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

            // Order history, newest first
            // The administrator does not place orders, so there is no history to show
            ViewBag.ShowOrders = !User.IsInRole("Administrator");
            ViewBag.Orders = ViewBag.ShowOrders
                ? _orderService.GetOrdersByUserID(customUser.UserID)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList()
                : new List<Order>();

            return View("Profile", customUser);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CancelOrder(int orderId)
        {
            var currentUser = _userService.GetCurrentUser();
            var order = _orderService.GetOrderById(orderId);

            // Only the owner can cancel, and only while the order is still pending
            if (currentUser == null || order == null || order.UserID != currentUser.UserID)
            {
                TempData["ProfileError"] = "The order was not found.";
            }
            else if (!string.Equals(order.Status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ProfileError"] = "Only pending orders can be cancelled.";
            }
            else
            {
                order.Status = "Canceled";
                _orderService.UpdateOrder(order);
                TempData["ProfileSuccess"] = $"Order #{orderId} was cancelled.";
            }

            // Return to the Order History tab
            return RedirectToAction(nameof(Index), null, null, "orders-tab");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(
            User model,
            IFormFile? profilePicture)
        {
            var currentUser = _userService.GetCurrentUser();

            if (currentUser == null)
            {
                return NotFound();
            }

            if (profilePicture != null && profilePicture.Length > 0)
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png" };
                var extension = Path.GetExtension(profilePicture.FileName).ToLowerInvariant();

                if (!allowed.Contains(extension))
                {
                    TempData["ProfileError"] = "Invalid format. Please use JPG or PNG.";
                    return RedirectToAction(nameof(Index));
                }
            }

            currentUser.FirstName = model.FirstName ?? currentUser.FirstName;
            currentUser.LastName = model.LastName ?? currentUser.LastName;
            currentUser.PhoneNumber = model.PhoneNumber ?? "";
            currentUser.Address = model.Address ?? "";

            _userService.UpdateUser(currentUser, profilePicture);

            TempData["ProfileSuccess"] = "Your profile has been updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            string currentPassword,
            string newPassword,
            string confirmPassword)
        {
            // The password belongs to the Identity account used for login
            var identityUser = await _userManager.GetUserAsync(User);

            if (identityUser == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            {
                TempData["ProfileError"] = "Please fill in all password fields.";
                return RedirectToAction(nameof(Index));
            }

            if (newPassword != confirmPassword)
            {
                TempData["ProfileError"] =
                    "The new password and confirmation password do not match.";

                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.ChangePasswordAsync(identityUser, currentPassword, newPassword);

            if (!result.Succeeded)
            {
                TempData["ProfileError"] =
                    string.Join(" ", result.Errors.Select(e => e.Description));

                return RedirectToAction(nameof(Index));
            }

            // Keeps the user logged in after the password change
            await _signInManager.RefreshSignInAsync(identityUser);

            TempData["PasswordSuccess"] = "Password updated successfully!";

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
