using FlorMoon.Models;
using FlorMoon.Services;
using FlorMoon.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Collections.Generic;

namespace FlorMoon.Controllers
{
    public class WishlistController : Controller
    {
        private readonly IWishlistService _wishlistService;
        private readonly IUserService _userService;
        private readonly IProductService _productService;

        public WishlistController(IWishlistService wishlistService, IUserService userService, IProductService productService)
        {
            _wishlistService = wishlistService;
            _userService = userService;
            _productService = productService;
        }

        // GET: /Wishlist
        [HttpGet]
        public IActionResult Index()
        {
            var loggedInEmail = User.Identity?.Name;

            if (string.IsNullOrEmpty(loggedInEmail))
            {
                return View(new List<Product>());
            }

            var user = _userService.GetUserByEmail(loggedInEmail);
            if (user == null)
            {
                user = new User
                {
                    Email = loggedInEmail,
                    FirstName = "",
                    LastName = "",
                    PhoneNumber = "",
                    Address = "",
                    Password = "IdentityManaged",
                    ProfilePicturePath = "/Images/default-avatar.png"
                };
                _userService.CreateUser(user);
                user = _userService.GetUserByEmail(loggedInEmail);
            }

            var wishlistItems = _wishlistService.GetUserWishlist(user.UserID);
            var products = wishlistItems.Select(w => w.Product).ToList();

            return View(products);
        }

        // POST: /Wishlist/ToggleWishlist
        [HttpPost]
        public IActionResult ToggleWishlist(int productId)
        {
            var loggedInEmail = User.Identity?.Name;

            if (!string.IsNullOrEmpty(loggedInEmail))
            {
                var user = _userService.GetUserByEmail(loggedInEmail);
                if (user != null)
                {
                    if (_wishlistService.IsInWishlist(user.UserID, productId))
                        _wishlistService.RemoveFromWishlist(user.UserID, productId);
                    else
                        _wishlistService.AddToWishlist(user.UserID, productId);
                }
            }

            var referer = Request.Headers["Referer"].ToString();
            return string.IsNullOrEmpty(referer) ? RedirectToAction("Index") : Redirect(referer);
        }

        [HttpGet]
        public IActionResult GetGuestProducts([FromQuery] List<int> ids)
        {
            if (ids == null || !ids.Any()) return Json(new List<object>());

            var products = ids.Select(id => _productService.GetProductById(id))
                              .Where(p => p != null)
                              .Select(p => new {
                                  productID = p.ProductID,
                                  productName = p.ProductName,
                                  price = p.Price,
                                  imagePath = p.ImagePath
                              }).ToList();

            return Json(products);
        }
    }
}