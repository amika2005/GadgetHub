using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GadgetHub.Customer.Models;
using GadgetHub.Customer.Services;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.Customer.Controllers;

public class HomeController : Controller
{
    private readonly ApiService _apiService;

    public HomeController(ApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var products = await _apiService.GetProductsAsync();
            var categories = await _apiService.GetCategoriesAsync();
            var brands = await _apiService.GetBrandsAsync();

            var viewModel = new HomeViewModel
            {
                FeaturedProducts = products.Take(8).ToList(),
                Categories = categories.Take(6).ToList(),
                Brands = brands.Take(6).ToList(),
                TotalProducts = products.Count
            };

            return View(viewModel);
        }
                    catch (Exception)
            {
                // Return empty view model if API is not available
                return View(new HomeViewModel());
            }
    }

    public IActionResult About()
    {
        return View();
    }

    public IActionResult Contact()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });
    }

    // Test API connection
    public async Task<IActionResult> TestApi()
    {
        try
        {
            var products = await _apiService.GetProductsAsync();
            return Json(new { success = true, count = products.Count, products = products });
        }
        catch (Exception)
        {
            return Json(new { success = false, error = "API connection failed" });
        }
    }
}


