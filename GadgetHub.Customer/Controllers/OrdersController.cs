using Microsoft.AspNetCore.Mvc;
using GadgetHub.Customer.Services;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.Customer.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ApiService _apiService;

        public OrdersController(ApiService apiService)
        {
            _apiService = apiService;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            try
            {
                
                
                ViewBag.Message = "To track your orders, please contact customer service with your order number.";
                return View();
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to load orders. Please try again later.";
                return View();
            }
        }

        // GET: Orders/Track/orderNumber
        public async Task<IActionResult> Track(string orderNumber)
        {
            if (string.IsNullOrEmpty(orderNumber))
            {
                TempData["Error"] = "Please provide a valid order number.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                
                
                var orderStatus = new
                {
                    OrderNumber = orderNumber,
                    Status = "Confirmed",
                    StatusMessage = "Your order has been confirmed and is being processed.",
                    EstimatedDelivery = DateTime.Now.AddDays(7).ToString("MMM dd, yyyy"),
                    LastUpdated = DateTime.Now.ToString("MMM dd, yyyy HH:mm")
                };

                ViewBag.OrderStatus = orderStatus;
                return View();
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to track order. Please try again later.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Orders/Confirmation/orderId
        public async Task<IActionResult> Confirmation(int orderId)
        {
            try
            {
                var order = await _apiService.GetOrderAsync(orderId);
                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("Index", "Home");
                }

                return View(order);
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to load order confirmation. Please try again later.";
                return RedirectToAction("Index", "Home");
            }
        }
    }
} 