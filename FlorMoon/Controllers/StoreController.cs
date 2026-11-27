using FlorMoon.Models;
using FlorMoon.Services;
using FlorMoon.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FlorMoon.Controllers
{
    public class StoreController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly IWishlistService _wishlistService;
        private readonly IUserService _userService;

        public StoreController(IProductService productService,
                              ICategoryService categoryService,
                              IWishlistService wishlistService,
                              IUserService userService)
        {
            _productService = productService;
            _categoryService = categoryService;
            _wishlistService = wishlistService;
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

            return View(product);
        }
    }
}