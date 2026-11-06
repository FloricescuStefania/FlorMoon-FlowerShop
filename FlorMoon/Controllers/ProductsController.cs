using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authorization;
using FlorMoon.Models;
using FlorMoon.Services.Interfaces;

namespace FlorMoon.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductsController(
            IProductService productService,
            ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        // GET: Products - READ
        public IActionResult Index()
        {
            var products = _productService.GetAllProducts();
            ViewBag.Categories = _categoryService.GetAllCategories();

            return View(products);
        }

        // GET: Products/Details/5 - READ
        public IActionResult Details(int? id)
        {
            if (id == null)
                return NotFound();

            var product = _productService.GetProductById(id.Value);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: Products/Product/5 - READ
        public IActionResult Product(int? id)
        {
            if (id == null)
                return NotFound();

            var product = _productService.GetProductById(id.Value);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // GET: Products/Create - CREATE
        [Authorize(Roles = "Administrator")]
        public IActionResult Create()
        {
            PopulateDropDowns();
            return View();
        }

        // POST: Products/Create - CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public IActionResult Create(
            [Bind("ProductID,ProductName,ProductDescription,Price,ImagePath,CategoryID")]
            Product product)
        {
            var imageFile = Request.Form.Files["imageFile"];

            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("", "Please choose a picture for the product.");
            }
            else
            {
                var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();

                if (!allowed.Contains(ext))
                    ModelState.AddModelError("", "Invalid format. Please use JPG, PNG, or WEBP.");
            }

            // ImagePath no longer comes from the form, we set it ourselves after the upload
            ModelState.Remove("ImagePath");

            if (ModelState.IsValid)
            {
                product.ImagePath = SaveImage(imageFile);
                _productService.CreateProduct(product);
                return RedirectToAction(nameof(Index));
            }

            PopulateDropDowns(product);
            return View(product);
        }

        // GET: Products/Edit/5 - UPDATE
        [Authorize(Roles = "Administrator")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var product = _productService.GetProductById(id.Value);

            if (product == null)
                return NotFound();

            PopulateDropDowns(product);
            return View(product);
        }

        // POST: Products/Edit/5 - UPDATE (with picture upload)
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public IActionResult Edit(
            int id,
            [Bind("ProductID,ProductName,ProductDescription,Price,ImagePath,CategoryID")]
            Product product)
        {
            if (id != product.ProductID)
                return NotFound();

            if (ModelState.IsValid)
            {
                var imageFile = Request.Form.Files["imageFile"];

                if (imageFile != null && imageFile.Length > 0)
                {
                    var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                    var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                    if (!allowed.Contains(ext))
                    {
                        ModelState.AddModelError("", "Invalid format. Please use JPG, PNG, or WEBP.");
                        PopulateDropDowns(product);
                        return View(product);
                    }

                    // wwwroot/Images/products
                    var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", "products");
                    Directory.CreateDirectory(folder);

                    // Unique name => avoids conflicts and browser caching issues
                    var fileName = Guid.NewGuid() + ext;

                    using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
                    {
                        imageFile.CopyTo(stream);
                    }

                    // Delete the old picture
                    DeleteOldImage(product.ImagePath);

                    product.ImagePath = "products/" + fileName;
                }

                try
                {
                    _productService.UpdateProduct(product);
                }
                catch
                {
                    if (!_productService.Exists(product.ProductID))
                        return NotFound();

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateDropDowns(product);
            return View(product);
        }

        // GET: Products/Delete/5 - DELETE
        [Authorize(Roles = "Administrator")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var product = _productService.GetProductById(id.Value);

            if (product == null)
                return NotFound();

            return View(product);
        }

        // POST: Products/Delete/5 - DELETE
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrator")]
        public IActionResult DeleteConfirmed(int id)
        {
            _productService.DeleteProduct(id);
            return RedirectToAction(nameof(Index));
        }

        // SEARCH - Search for products
        public IActionResult Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return View("SearchResults", new List<Product>());
            }

            var results = _productService.GetAllProducts()
                .Where(p => p.ProductName != null &&
                    p.ProductName.Contains(
                        query,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            return View("SearchResults", results);
        }

        // Helper method for categories
        private void PopulateDropDowns(Product product = null)
        {
            ViewData["CategoryID"] = new SelectList(
                _categoryService.GetAllCategories(),
                "CategoryID",
                "CategoryName",
                product?.CategoryID
            );
        }

        // Saves the picture in wwwroot/Images/products and returns "products/name.ext"
        private string SaveImage(Microsoft.AspNetCore.Http.IFormFile imageFile)
        {
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", "products");
            Directory.CreateDirectory(folder);

            var fileName = Guid.NewGuid() + ext;

            using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            {
                imageFile.CopyTo(stream);
            }

            return "products/" + fileName;
        }

        // Deletes the old picture, only if it is located in Images/products (ImagePath = "products/name.jpg")
        private void DeleteOldImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !imagePath.StartsWith("products/"))
                return;

            var oldPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "Images",
                imagePath.Replace('/', Path.DirectorySeparatorChar));

            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);
        }
    }
}