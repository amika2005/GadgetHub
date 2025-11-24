using Microsoft.AspNetCore.Mvc;
using GadgetHub.Customer.Services;
using GadgetHub.Shared.DTOs;
using GadgetHub.Shared.Models;

namespace GadgetHub.Customer.Controllers
{
    public class CartController : Controller
    {
        private readonly CartService _cartService;
        private readonly ApiService _apiService;

        public CartController(CartService cartService, ApiService apiService)
        {
            _cartService = cartService;
            _apiService = apiService;
        }

        public IActionResult Index()
        {
            return View(_cartService.Items.ToList());
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            try
            {
                _cartService.UpdateQuantity(productId, quantity);
                TempData["Success"] = "Cart updated successfully!";
                Response.Headers.Add("X-Cart-Updated", "true");
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to update cart. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult RemoveItem(int productId)
        {
            try
            {
                _cartService.RemoveItem(productId);
                TempData["Success"] = "Item removed from cart successfully!";
                Response.Headers.Add("X-Cart-Updated", "true");
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to remove item from cart. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult ClearCart()
        {
            try
            {
                _cartService.ClearCart();
                TempData["Success"] = "Cart cleared successfully!";
                Response.Headers.Add("X-Cart-Updated", "true");
            }
            catch (Exception)
            {
                TempData["Error"] = "Unable to clear cart. Please try again.";
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Checkout()
        {
            if (!_cartService.Items.Any())
            {
                TempData["Error"] = "Your cart is empty. Please add some items before checkout.";
                return RedirectToAction("Index", "Products");
            }

            return View(new CheckoutViewModel
            {
                CartItems = _cartService.Items.ToList(),
                TotalAmount = _cartService.TotalAmount,
                Customer = new CreateCustomerDto()
            });
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            if (!_cartService.Items.Any())
            {
                TempData["Error"] = "Your cart is empty. Please add some items before checkout.";
                return RedirectToAction("Index", "Products");
            }

            if (!ModelState.IsValid)
            {
                model.CartItems = _cartService.Items.ToList();
                model.TotalAmount = _cartService.TotalAmount;
                return View(model);
            }

            try
            {
                // Create or get customer
                CustomerDto? customer = null;
                
                if (model.ExistingCustomerId.HasValue)
                {
                    customer = await _apiService.GetCustomerAsync(model.ExistingCustomerId.Value);
                }
                else
                {
                    customer = await _apiService.CreateCustomerAsync(model.Customer);
                }

                if (customer == null)
                {
                    ModelState.AddModelError("", "Unable to create or find customer. Please try again.");
                    model.CartItems = _cartService.Items.ToList();
                    model.TotalAmount = _cartService.TotalAmount;
                    return View(model);
                }

                // Create order
                var createOrderDto = _cartService.CreateOrderDto(customer.Id);
                createOrderDto.Notes = model.OrderNotes ?? "";

                var order = await _apiService.CreateOrderAsync(createOrderDto);
                if (order == null)
                {
                    ModelState.AddModelError("", "Unable to create order. Please try again.");
                    model.CartItems = _cartService.Items.ToList();
                    model.TotalAmount = _cartService.TotalAmount;
                    return View(model);
                }

                // Clear cart after successful order
                _cartService.ClearCart();

                TempData["Success"] = $"Order {order.OrderNumber} created successfully!";
                return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "An error occurred while processing your order. Please try again.");
                model.CartItems = _cartService.Items.ToList();
                model.TotalAmount = _cartService.TotalAmount;
                return View(model);
            }
        }

        public async Task<IActionResult> OrderConfirmation(int orderId)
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
                TempData["Error"] = "Unable to load order details. Please try again later.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchCustomer(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Json(new List<object>());
            }

            try
            {
                var customers = await _apiService.SearchCustomersAsync(query);
                var result = customers.Select(c => new
                {
                    id = c.Id,
                    name = c.FullName,
                    email = c.Email
                }).ToList();

                return Json(result);
            }
            catch (Exception)
            {
                return Json(new List<object>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> RequestQuotations(string customerName, string customerEmail, string? customerPhone, string deliveryAddress, string? specialRequirements)
        {
            if (!_cartService.Items.Any())
            {
                TempData["Error"] = "Your cart is empty. Please add some items before requesting quotations.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Create customer
                var nameParts = customerName.Split(' ', 2);
                var customerDto = new CreateCustomerDto
                {
                    FirstName = nameParts[0],
                    LastName = nameParts.Length > 1 ? nameParts[1] : "",
                    Email = customerEmail,
                    Phone = customerPhone ?? "",
                    Address = deliveryAddress
                };

                // Try to create customer, but handle existing email gracefully
                CustomerDto? customer = null;
                try
                {
                    customer = await _apiService.CreateCustomerAsync(customerDto);
                }
                catch (HttpRequestException ex) when (ex.Message.Contains("already exists"))
                {
                    // Customer already exists, try to find them by email
                    var customers = await _apiService.SearchCustomersAsync(customerEmail);
                    customer = customers.FirstOrDefault(c => c.Email.Equals(customerEmail, StringComparison.OrdinalIgnoreCase));
                    
                    if (customer == null)
                    {
                        TempData["Error"] = "Customer with this email already exists but could not be retrieved. Please use a different email.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                if (customer == null)
                {
                    TempData["Error"] = "Unable to create customer. Please try again.";
                    return RedirectToAction(nameof(Index));
                }

                // Create order for quotation request
                var createOrderDto = _cartService.CreateOrderDto(customer.Id);
                createOrderDto.Notes = $"Quotation Request - {specialRequirements ?? "No special requirements"}";
                createOrderDto.Status = OrderStatus.PendingQuotation;

                var order = await _apiService.CreateOrderAsync(createOrderDto);
                if (order == null)
                {
                    TempData["Error"] = "Unable to create quotation request. Please try again.";
                    return RedirectToAction(nameof(Index));
                }

                // Get all distributors and send quotation requests
                try
                {
                    var distributors = await _apiService.GetDistributorsAsync();
                    if (distributors.Any())
                    {
                        var quotationRequest = new CreateQuotationRequestDto
                        {
                            OrderId = order.Id,
                            DistributorIds = distributors.Select(d => d.Id).ToList()
                        };

                        var quotationSuccess = await _apiService.RequestQuotationsAsync(quotationRequest);
                        if (!quotationSuccess)
                        {
                            TempData["Warning"] = "Order created but quotation requests failed. Admin will handle this manually.";
                        }
                    }
                    else
                    {
                        TempData["Warning"] = "Order created but no distributors available. Admin will handle this manually.";
                    }
                }
                catch (Exception ex)
                {
                    TempData["Warning"] = $"Order created but quotation requests failed: {ex.Message}. Admin will handle this manually.";
                }

                // Clear cart after successful quotation request
                _cartService.ClearCart();

                TempData["Success"] = $"Quotation request {order.OrderNumber} submitted successfully! We'll contact you with quotes from our distributors.";
                return RedirectToAction("QuotationConfirmation", new { orderId = order.Id });
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] = $"API Error: {ex.Message}. Please ensure the API is running.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred while submitting your quotation request: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string customerName, string customerEmail, string? customerPhone, string deliveryAddress)
        {
            if (!_cartService.Items.Any())
            {
                TempData["Error"] = "Your cart is empty. Please add some items before placing an order.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                // Create customer
                var nameParts = customerName.Split(' ', 2);
                var customerDto = new CreateCustomerDto
                {
                    FirstName = nameParts[0],
                    LastName = nameParts.Length > 1 ? nameParts[1] : "",
                    Email = customerEmail,
                    Phone = customerPhone ?? "",
                    Address = deliveryAddress
                };

                // Try to create customer, but handle existing email gracefully
                CustomerDto? customer = null;
                try
                {
                    customer = await _apiService.CreateCustomerAsync(customerDto);
                }
                catch (HttpRequestException ex) when (ex.Message.Contains("already exists"))
                {
                    // Customer already exists, try to find them by email
                    var customers = await _apiService.SearchCustomersAsync(customerEmail);
                    customer = customers.FirstOrDefault(c => c.Email.Equals(customerEmail, StringComparison.OrdinalIgnoreCase));
                    
                    if (customer == null)
                    {
                        TempData["Error"] = "Customer with this email already exists but could not be retrieved. Please use a different email.";
                        return RedirectToAction(nameof(Index));
                    }
                }

                if (customer == null)
                {
                    TempData["Error"] = "Unable to create customer. Please try again.";
                    return RedirectToAction(nameof(Index));
                }

                // Create order
                var createOrderDto = _cartService.CreateOrderDto(customer.Id);
                createOrderDto.Status = OrderStatus.Pending;

                var order = await _apiService.CreateOrderAsync(createOrderDto);
                if (order == null)
                {
                    TempData["Error"] = "Unable to create order. Please try again.";
                    return RedirectToAction(nameof(Index));
                }

                // Clear cart after successful order
                _cartService.ClearCart();

                TempData["Success"] = $"Order {order.OrderNumber} placed successfully! We'll process it immediately.";
                return RedirectToAction("OrderConfirmation", new { orderId = order.Id });
            }
            catch (HttpRequestException ex)
            {
                TempData["Error"] = $"API Error: {ex.Message}. Please ensure the API is running.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"An error occurred while placing your order: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> QuotationConfirmation(int orderId)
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
                TempData["Error"] = "Unable to load order details. Please try again later.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult GetCartCount()
        {
            return Json(new { count = _cartService.ItemCount });
        }

        [HttpGet]
        public async Task<IActionResult> TestApi()
        {
            try
            {
                var isHealthy = await _apiService.IsApiHealthyAsync();
                if (!isHealthy)
                {
                    return Json(new { 
                        success = false, 
                        error = "API is not responding",
                        message = "Please ensure the API is running on https://localhost:7250"
                    });
                }

                var products = await _apiService.GetProductsAsync();
                var distributors = await _apiService.GetDistributorsAsync();
                return Json(new { 
                    success = true, 
                    productsCount = products.Count,
                    distributorsCount = distributors.Count,
                    message = "API is working correctly"
                });
            }
            catch (HttpRequestException ex)
            {
                return Json(new { 
                    success = false, 
                    error = ex.Message,
                    message = "API connection failed - please ensure the API is running"
                });
            }
            catch (Exception ex)
            {
                return Json(new { 
                    success = false, 
                    error = ex.Message,
                    message = "Unexpected error occurred"
                });
            }
        }
    }

    public class CheckoutViewModel
    {
        public List<CartItem> CartItems { get; set; } = new();
        public decimal TotalAmount { get; set; }
        public CreateCustomerDto Customer { get; set; } = new();
        public int? ExistingCustomerId { get; set; }
        public string? OrderNotes { get; set; }
    }
}