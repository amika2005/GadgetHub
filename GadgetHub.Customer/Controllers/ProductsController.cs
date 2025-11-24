using Microsoft.AspNetCore.Mvc;
using GadgetHub.Customer.Services;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.Customer.Controllers
{
    public class ProductsController : Controller
    {
        private readonly ApiService _apiService;
        private readonly CartService _cartService;

        public ProductsController(ApiService apiService, CartService cartService)
        {
            _apiService = apiService;
            _cartService = cartService;
        }

        public async Task<IActionResult> Index(string? category, string? brand, string? search)
        {
            try
            {
                var products = await _apiService.GetProductsAsync();
                
                // Filter by category
                if (!string.IsNullOrEmpty(category))
                {
                    products = products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                // Filter by brand
                if (!string.IsNullOrEmpty(brand))
                {
                    products = products.Where(p => p.Brand.Equals(brand, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                // Filter by search term
                if (!string.IsNullOrEmpty(search))
                {
                    products = products.Where(p => 
                        p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        p.Description.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        p.Brand.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        p.Category.Contains(search, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }

                // Get filter options
                ViewBag.Categories = await _apiService.GetCategoriesAsync();
                ViewBag.Brands = await _apiService.GetBrandsAsync();
                ViewBag.SelectedCategory = category;
                ViewBag.SelectedBrand = brand;
                ViewBag.SearchTerm = search;

                return View(products);
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] = $"API connection error: {ex.Message}. Please ensure the API is running.";
                return View(new List<ProductDto>());
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to load products. Please try again later.";
                return View(new List<ProductDto>());
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var product = await _apiService.GetProductAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                return View(product);
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to load product details. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            try
            {
                var product = await _apiService.GetProductAsync(productId);
                if (product == null)
                {
                    TempData["Error"] = "Product not found.";
                    return RedirectToAction(nameof(Index));
                }

                _cartService.AddItem(product, quantity);
                TempData["Success"] = $"{product.Name} added to cart successfully!";
                Response.Headers.Add("X-Cart-Updated", "true");

                return RedirectToAction(nameof(Details), new { id = productId });
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to add product to cart. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpGet]
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index), new { search = query });
        }

        [HttpGet]
        public async Task<IActionResult> Category(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index), new { category = category });
        }

        [HttpGet]
        public async Task<IActionResult> Brand(string brand)
        {
            if (string.IsNullOrWhiteSpace(brand))
            {
                return RedirectToAction(nameof(Index));
            }

            return RedirectToAction(nameof(Index), new { brand = brand });
        }
    }
}