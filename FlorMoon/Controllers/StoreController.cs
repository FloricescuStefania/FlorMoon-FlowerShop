using FlorMoon.Models;
using FlorMoon.Services;
using FlorMoon.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FlorMoon.Controllers
{
    public class StoreController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IReviewService _reviewService;
        private readonly IWishlistService _wishlistService;
        private readonly IUserService _userService;

        public StoreController(IProductService productService,
                              ICategoryService categoryService,
                              IReviewService reviewService,
                              IWishlistService wishlistService,
                              IUserService userService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _wishlistService = wishlistService;
            _reviewService = reviewService;
            _userService = userService;
        }

        public IActionResult Index(string category, string sort)
        {
            var products = _productService.GetAllProducts();

            if (!string.IsNullOrEmpty(category))
                products = products.Where(p => p.Categories?.CategoryName == category).ToList();

            products = sort switch
            {
                "price_asc" => products.OrderBy(p => p.Price).ToList(),
                "price_desc" => products.OrderByDescending(p => p.Price).ToList(),
                _ => products
            };

            var favoriteIds = new List<int>();
            var loggedInEmail = User.Identity?.Name;

            if (!string.IsNullOrEmpty(loggedInEmail))
            {
                var user = _userService.GetUserByEmail(loggedInEmail);
                if (user != null)
                {
                    favoriteIds = _wishlistService.GetUserWishlist(user.UserID)
                                                 .Select(w => w.ProductID)
                                                 .ToList();
                }
            }

            ViewBag.FavoriteIds = favoriteIds;
            ViewBag.Categories = _categoryService.GetAllCategories();
            ViewBag.CurrentCategory = category;
            ViewBag.CurrentSort = sort;
            return View(products);
        }

        // --- Search function ---
        public IActionResult Search(string searchTerm)
        {
            var products = _productService.GetAllProducts();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                products = products.Where(p =>
                    (!string.IsNullOrEmpty(p.ProductName) && p.ProductName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(p.ProductDescription) && p.ProductDescription.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            ViewBag.SearchTerm = searchTerm;
            return View(products);
        }

        [Route("Store/Product/{id}")]
        public IActionResult Product(int id)
        {
            var product = _productService.GetProductById(id);
            if (product == null) return NotFound();

            ViewBag.Reviews = _reviewService.GetReviewsByProductId(id);

            var loggedInEmail = User.Identity?.Name;
            if (!string.IsNullOrEmpty(loggedInEmail))
            {
                var currentUser = _userService.GetUserByEmail(loggedInEmail);
                if (currentUser != null)
                {
                    ViewBag.CurrentUserID = currentUser.UserID;
                }
            }

            return View(product);
        }

        // --- ADD REVIEW ---
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult AddReview(int ProductID, int Rating, string Text)
        {
            if (User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Administrators are not allowed to add reviews.";
                return RedirectToAction("Product", new { id = ProductID });
            }

            if (!string.IsNullOrEmpty(Text))
            {
                var loggedInEmail = User.Identity?.Name;
                if (!string.IsNullOrEmpty(loggedInEmail))
                {
                    var currentUser = _userService.GetUserByEmail(loggedInEmail);
                    if (currentUser != null)
                    {
                        var existingReview = _reviewService.GetReviewsByProductId(ProductID)
                            .FirstOrDefault(r => r.UserID == currentUser.UserID);

                        if (existingReview != null)
                        {
                            TempData["ErrorMessage"] = "You have already reviewed this product.";
                            return RedirectToAction("Product", new { id = ProductID });
                        }

                        var review = new Review
                        {
                            ProductID = ProductID,
                            Rating = Rating,
                            Text = Text,
                            UserID = currentUser.UserID
                        };
                        _reviewService.AddReview(review);
                        TempData["SuccessMessage"] = "Review added successfully!";
                    }
                }
            }
            return RedirectToAction("Product", new { id = ProductID });
        }

        // --- EDIT REVIEW ---
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult EditReview(int ReviewID, int ProductID, int Rating, string Text)
        {
            if (User.Identity.IsAuthenticated && User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "Administrators cannot edit reviews.";
                return RedirectToAction("Product", new { id = ProductID });
            }

            var existingReview = _reviewService.GetReviewById(ReviewID);
            if (existingReview != null && IsOwnReview(existingReview))
            {
                existingReview.Rating = Rating;
                existingReview.Text = Text;
                _reviewService.UpdateReview(existingReview);
                TempData["SuccessMessage"] = "The review has been modified.";
            }
            return RedirectToAction("Product", new { id = ProductID });
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteReview(int reviewId, int productId)
        {
            if (User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "To delete reviews as an Admin, use the Review Management panel.";
                return RedirectToAction("Product", new { id = productId });
            }

            var existingReview = _reviewService.GetReviewById(reviewId);
            if (existingReview != null && IsOwnReview(existingReview))
            {
                _reviewService.DeleteReview(reviewId);
                TempData["SuccessMessage"] = "Your review has been deleted.";
            }
            return RedirectToAction("Product", new { id = productId });
        }

        private bool IsOwnReview(Review review)
        {
            var user = _userService.GetCurrentUser();
            return user != null && review.UserID == user.UserID;
        }
    }
}