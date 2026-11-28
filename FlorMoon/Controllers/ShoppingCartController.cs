using FlorMoon.Data;
using FlorMoon.Models;
using FlorMoon.Repository.Interfaces;
using FlorMoon.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FlorMoon.Controllers
{
    public class ShoppingCartController : Controller
    {
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IProductService _productService;
        private readonly IUserService _userService;

        public ShoppingCartController(IShoppingCartService shoppingCartService, IProductService productService, IRepositoryWrapper repositoryWrapper, IUserService userService)
        {
            _shoppingCartService = shoppingCartService;
            _productService = productService;
            _userService = userService;
        }

        public IActionResult Index()
        {
            if (User.Identity.IsAuthenticated && User.IsInRole("Administrator"))
            {
                TempData["ErrorMessage"] = "Administrator accounts cannot add products to the cart.";
                return RedirectToAction("Index", "Home");
            }

            var user = _userService.GetCurrentUser();
            if (user == null)
            {
                return Redirect("/Identity/Account/Login");
            }

            var cart = _shoppingCartService.GetShoppingCartByUserID(user.UserID);
            if (cart == null)
                return View(new List<ShoppingCartItem>());

            var items = cart.ShoppingCartItems?.ToList() ?? new List<ShoppingCartItem>();
            return View(items);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity = 1)
        {
            if (User.Identity.IsAuthenticated && User.IsInRole("Administrator"))
            {
                TempData["ErrorMessage"] = "Administrator accounts cannot add products to the cart.";
                return Redirect(Request.Headers["Referer"].ToString() ?? "/Store");
            }

            var user = _userService.GetCurrentUser();

            if (user == null)
            {
                string localPath = "/Store";
                string refererUrl = Request.Headers["Referer"].ToString();

                if (!string.IsNullOrEmpty(refererUrl) && Uri.TryCreate(refererUrl, UriKind.Absolute, out Uri uri))
                {
                    localPath = uri.PathAndQuery;
                }

                return Redirect($"/Identity/Account/Login?ReturnUrl={Uri.EscapeDataString(localPath)}");
            }

            var cart = _shoppingCartService.GetShoppingCartByUserID(user.UserID);
            if (cart == null)
            {
                cart = new ShoppingCart
                {
                    userID = user.UserID,
                };
                _shoppingCartService.CreateShoppingCart(cart);
            }

            var product = _productService.GetProductById(productId);
            if (product != null)
            {
                _shoppingCartService.AddToCart(product, quantity, user.UserID);
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/Store");
        }

        [HttpPost]
        public IActionResult RemoveFromCart(int itemId)
        {
            var user = _userService.GetCurrentUser();
            if (user == null) return Redirect("/Identity/Account/Login");

            var cart = _shoppingCartService.GetShoppingCartByUserID(user.UserID);
            var item = cart?.ShoppingCartItems?.FirstOrDefault(i => i.ShoppingCartItemID == itemId);
            if (item != null)
            {
                item.Products = null;

                _shoppingCartService.RemoveItemFromCart(item);
            }

            return Redirect(Request.Headers["Referer"].ToString() ?? "/ShoppingCart");
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            var user = _userService.GetCurrentUser();
            if (user == null) return Redirect("/Identity/Account/Login");

            _shoppingCartService.ClearShoppingCart(user.UserID);
            return Redirect(Request.Headers["Referer"].ToString() ?? "/ShoppingCart");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int itemId, string action)
        {
            var user = _userService.GetCurrentUser();
            if (user == null) return Redirect("/Identity/Account/Login");

            var cart = _shoppingCartService.GetShoppingCartByUserID(user.UserID);
            var item = cart?.ShoppingCartItems?.FirstOrDefault(i => i.ShoppingCartItemID == itemId);

            if (item != null)
            {
                if (action == "increase")
                    item.Quantity += 1;
                else if (action == "decrease" && item.Quantity > 1)
                    item.Quantity -= 1;

                item.Products = null;

                _shoppingCartService.Update(item);
            }

            return RedirectToAction("Index");
        }
    }
}