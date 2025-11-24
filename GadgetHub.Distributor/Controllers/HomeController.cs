using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using GadgetHub.Distributor.Models;
using GadgetHub.Shared.Data;
using Microsoft.EntityFrameworkCore;

namespace GadgetHub.Distributor.Controllers;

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
            var dashboardViewModel = new DistributorDashboardViewModel
            {
                TotalProducts = await _context.Products.Where(p => p.IsActive).CountAsync(),
                TotalOrders = await _context.Orders.CountAsync(),
                TotalRevenue = await _context.Orders.SumAsync(o => o.TotalAmount),
                PendingOrders = await _context.Orders.Where(o => o.Status == GadgetHub.Shared.Models.OrderStatus.Pending).CountAsync(),
                RecentOrders = await _context.Orders
                    .Include(o => o.Customer)
                    .OrderByDescending(o => o.CreatedAt)
                    .Take(5)
                    .Select(o => new DistributorOrderViewModel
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
                    .Select(p => new DistributorProductViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Category = p.Category,
                        BasePrice = p.BasePrice,
                        StockQuantity = p.StockQuantity,
                        DistributorPrice = p.DistributorPrice
                    })
                    .ToListAsync()
            };

            return View(dashboardViewModel);
        }
        catch (Exception)
        {
            _logger.LogError("Error loading dashboard data");
            
            // Return dashboard with default values if database is not available
            var dashboardViewModel = new DistributorDashboardViewModel
            {
                TotalProducts = 0,
                TotalOrders = 0,
                TotalRevenue = 0,
                PendingOrders = 0,
                RecentOrders = new List<DistributorOrderViewModel>(),
                TopProducts = new List<DistributorProductViewModel>()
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
