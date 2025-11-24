using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GadgetHub.Admin.Models;
using GadgetHub.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace GadgetHub.Admin.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly GadgetHubDbContext _context;

    public HomeController(ILogger<HomeController> logger, GadgetHubDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        try
        {
            var dashboardViewModel = new DashboardViewModel
            {
                TotalCustomers = await _context.Customers.Where(c => c.IsActive).CountAsync(),
                TotalDistributors = await _context.Distributors.Where(d => d.IsActive).CountAsync(),
                TotalProducts = await _context.Products.Where(p => p.IsActive).CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(),
                RecentOrders = await _context.Orders
                    .Include(o => o.Customer)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(5)
                    .Select(o => new RecentOrderViewModel
                    {
                        Id = o.Id,
                        CustomerName = o.Customer.FullName,
                        TotalAmount = o.TotalAmount,
                        Status = o.StatusString,
                        CreatedAt = o.CreatedAt
                    })
                    .ToListAsync(),
                TopProducts = await _context.Products
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.BasePrice)
                    .Take(5)
                    .Select(p => new TopProductViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Category = p.Category,
                        BasePrice = p.BasePrice,
                        StockQuantity = p.StockQuantity
                    })
                    .ToListAsync()
            };

            return View(dashboardViewModel);
        }
        catch (Exception)
        {
            _logger.LogError("Error loading dashboard data");
            
            // Return dashboard with default values if database is not available
            var dashboardViewModel = new DashboardViewModel
            {
                TotalCustomers = 0,
                TotalDistributors = 0,
                TotalProducts = 0,
                TotalOrders = 0,
                RecentOrders = new List<RecentOrderViewModel>(),
                TopProducts = new List<TopProductViewModel>()
            };

            return View(dashboardViewModel);
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
