using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using FlorMoon.Models;
using FlorMoon.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FlorMoon.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IOrderService _orderService;
        private readonly IReviewService _reviewService;
        private readonly IUserService _userService;
        private readonly IProductService _productService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            UserManager<IdentityUser> userManager,
            IOrderService orderService,
            IReviewService reviewService,
            IUserService userService,
            IProductService productService,
            ILogger<AdminController> logger)
        {
            _userManager = userManager;
            _orderService = orderService;
            _reviewService = reviewService;
            _userService = userService;
            _productService = productService;
            _logger = logger;
        }

        // GET Admin/Users
        [HttpGet]
        public IActionResult Users()
        {
            if (User.Identity?.Name != "admin@flormoon.com") return Forbid();

            try
            {
                var users = _userService.GetAllUsers().ToList(); 
                return View(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching users for FlorMoon");
                TempData["ErrorMessage"] = "An error occurred while retrieving users.";
                return View(new List<User>());
            }
        }

        // POST Admin/DeleteUser
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            if (User.Identity?.Name != "admin@flormoon.com") return Forbid();

            try
            {
                // The Users page sends the profile ID; the login account is found by email
                var profile = _userService.GetUserById(userId);
                if (profile == null)
                {
                    TempData["ErrorMessage"] = "User was not found.";
                    return RedirectToAction(nameof(Users));
                }

                if (string.Equals(profile.Email, User.Identity.Name, StringComparison.OrdinalIgnoreCase))
                {
                    TempData["ErrorMessage"] = "You cannot delete your own administrator account!";
                    return RedirectToAction(nameof(Users));
                }

                var identityUser = await _userManager.FindByEmailAsync(profile.Email);
                var result = identityUser == null
                    ? IdentityResult.Success
                    : await _userManager.DeleteAsync(identityUser);

                if (result.Succeeded)
                {
                    _userService.DeleteUser(userId);
                    TempData["SuccessMessage"] = "User has been permanently deleted.";
                }
                else
                {
                    TempData["ErrorMessage"] = "An error occurred from the Identity system while deleting the user.";
                }

                return RedirectToAction(nameof(Users));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred during user deletion");
                TempData["ErrorMessage"] = "A critical error occurred while deleting the user.";
                return RedirectToAction(nameof(Users));
            }
        }

        // GET Admin/AllOrders
        [HttpGet]
        public IActionResult AllOrders()
        {
            if (User.Identity?.Name != "admin@flormoon.com") return Forbid();

            try
            {
                var orders = _orderService.GetAllOrders();
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching orders for FlorMoon");
                TempData["ErrorMessage"] = "An error occurred while retrieving orders.";
                return View(new List<Order>());
            }
        }

        // UpdateOrderStatus
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateOrderStatus(int orderId, string status)
        {
            if (User.Identity?.Name != "admin@flormoon.com") return Forbid();

            try
            {
                var order = _orderService.GetOrderById(orderId);
                if (order == null)
                {
                    return NotFound();
                }

                order.Status = status;
                _orderService.UpdateOrder(order);

                TempData["SuccessMessage"] = $"Order status #{orderId} was updated to '{status}'.";
                return RedirectToAction(nameof(AllOrders));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error when changing order status in Admin");
                TempData["ErrorMessage"] = "The order status could not be changed.";
                return RedirectToAction(nameof(AllOrders));
            }
        }

        // GET Admin/AllReviews
        [HttpGet]
        public IActionResult AllReviews()
        {
            if (User.Identity?.Name != "admin@flormoon.com") return Forbid();

            try
            {
                var reviews = _reviewService.GetAllReviews();
                return View(reviews);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching reviews for FlorMoon Admin");
                TempData["ErrorMessage"] = "An error occurred while retrieving reviews.";
                return View(new List<Review>());
            }
        }

        // POST Admin/DeleteReview
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteReview(int reviewId)
        {
            if (User.Identity?.Name != "admin@flormoon.com") return Forbid();

            try
            {
                _reviewService.DeleteReview(reviewId);
                TempData["SuccessMessage"] = "The review was successfully deleted.";
                return RedirectToAction(nameof(AllReviews));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting review");
                TempData["ErrorMessage"] = "Could not delete review.";
                return RedirectToAction(nameof(AllReviews));
            }
        }
    }
}