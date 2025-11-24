using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;

namespace GadgetHub.Admin.Controllers
{
    public class OrdersController : Controller
    {
        private readonly GadgetHubDbContext _context;
        private readonly GadgetHub.Shared.Services.INotificationService _notificationService;

        public OrdersController(GadgetHubDbContext context, GadgetHub.Shared.Services.INotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        // GET: Orders
        public async Task<IActionResult> Index()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Distributor)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();

            return View(orders);
        }

        // GET: Orders/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.Distributor)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Orders/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Customers = await _context.Customers.Where(c => c.IsActive).ToListAsync();
            ViewBag.Distributors = await _context.Distributors.Where(d => d.IsActive).ToListAsync();
            ViewBag.Products = await _context.Products.Where(p => p.IsActive).ToListAsync();

            return View();
        }

        // POST: Orders/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,DistributorId,Notes")] Order order)
        {
            if (ModelState.IsValid)
            {
                order.OrderNumber = $"ORD-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}";
                order.Status = OrderStatus.Pending;
                order.CreatedAt = DateTime.UtcNow;
                order.UpdatedAt = DateTime.UtcNow;

                _context.Add(order);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Order created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Customers = await _context.Customers.Where(c => c.IsActive).ToListAsync();
            ViewBag.Distributors = await _context.Distributors.Where(d => d.IsActive).ToListAsync();
            ViewBag.Products = await _context.Products.Where(p => p.IsActive).ToListAsync();

            return View(order);
        }

        // GET: Orders/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            ViewBag.Customers = await _context.Customers.Where(c => c.IsActive).ToListAsync();
            ViewBag.Distributors = await _context.Distributors.Where(d => d.IsActive).ToListAsync();

            return View(order);
        }

        // POST: Orders/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CustomerId,DistributorId,Status,Notes")] Order order)
        {
            if (id != order.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingOrder = await _context.Orders.FindAsync(id);
                    if (existingOrder == null)
                    {
                        return NotFound();
                    }

                    existingOrder.CustomerId = order.CustomerId;
                    existingOrder.DistributorId = order.DistributorId;
                    existingOrder.Status = order.Status;
                    existingOrder.Notes = order.Notes;
                    existingOrder.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Order updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Customers = await _context.Customers.Where(c => c.IsActive).ToListAsync();
            ViewBag.Distributors = await _context.Distributors.Where(d => d.IsActive).ToListAsync();

            return View(order);
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }

        // POST: Orders/SendQuotationRequest/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendQuotationRequest(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                TempData["Error"] = "Order not found.";
                return RedirectToAction(nameof(Index));
            }

            if (order.Status != OrderStatus.PendingQuotation && order.Status != OrderStatus.Pending)
            {
                TempData["Error"] = "This order is not eligible for quotation requests.";
                return RedirectToAction(nameof(Details), new { id });
            }

            try
            {
                // Get all active distributors
                var distributors = await _context.Distributors.Where(d => d.IsActive).ToListAsync();

                if (!distributors.Any())
                {
                    TempData["Error"] = "No active distributors found. Please add distributors first.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                // Check if quotation requests already exist for this order
                var existingRequests = await _context.QuotationRequests
                    .Where(qr => qr.OrderId == order.Id)
                    .ToListAsync();

                if (existingRequests.Any())
                {
                    TempData["Warning"] = "Quotation requests have already been sent for this order.";
                    return RedirectToAction(nameof(Details), new { id });
                }

                var quotationRequestsCreated = 0;
                foreach (var distributor in distributors)
                {
                    // Create quotation request for each distributor
                    var quotationRequest = new QuotationRequest
                    {
                        OrderId = order.Id,
                        DistributorId = distributor.Id,
                        Status = QuotationStatus.Requested,
                        RequestDate = DateTime.UtcNow,
                        Notes = $"Quotation request for order {order.OrderNumber} - {order.Customer?.FullName}",
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    _context.QuotationRequests.Add(quotationRequest);
                    quotationRequestsCreated++;
                }

                // Update order status
                order.Status = OrderStatus.QuotationSent;
                order.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Success message with green styling
                TempData["Success"] = $"✅ Quotation request sent successfully to {quotationRequestsCreated} distributors! Distributors will be notified and can submit their quotations.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"❌ An error occurred while sending quotation requests: {ex.Message}";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Orders/CompareQuotations/5
        public async Task<IActionResult> CompareQuotations(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return NotFound();
            }

            // Get all quotations for this order
            var quotations = await _context.Quotations
                .Include(q => q.Distributor)
                .Include(q => q.QuotationItems)
                .ThenInclude(qi => qi.Product)
                .Where(q => q.OrderId == order.Id)
                .ToListAsync();

            ViewBag.Order = order;
            ViewBag.Quotations = quotations;

            return View();
        }

        // POST: Orders/PlaceOrderWithDistributor/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrderWithDistributor(int orderId, int quotationId)
        {
            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            var quotation = await _context.Quotations
                .Include(q => q.Distributor)
                .FirstOrDefaultAsync(q => q.Id == quotationId);

            if (order == null || quotation == null)
            {
                return NotFound();
            }

            try
            {
                // Update order with selected distributor
                order.DistributorId = quotation.DistributorId;
                order.Status = OrderStatus.Confirmed;
                order.UpdatedAt = DateTime.UtcNow;

                // Update quotation status
                quotation.Status = QuotationStatus.Accepted;
                quotation.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Send notification to customer
                await _notificationService.SendOrderConfirmationAsync(order);

                TempData["Success"] = $"Order placed with {quotation.Distributor.Name} successfully! Customer has been notified.";
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while placing the order.";
            }

            return RedirectToAction(nameof(Details), new { id = orderId });
        }

        // POST: Orders/ConfirmOrder/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            try
            {
                order.Status = OrderStatus.Shipped;
                order.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Send notification to customer
                await _notificationService.SendOrderShippedAsync(order);

                TempData["Success"] = "Order confirmed and marked as shipped! Customer has been notified.";
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while confirming the order.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // POST: Orders/DeliverOrder/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeliverOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            try
            {
                order.Status = OrderStatus.Delivered;
                order.ActualDeliveryDate = DateTime.UtcNow;
                order.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Send notification to customer
                await _notificationService.SendOrderDeliveredAsync(order);

                TempData["Success"] = "Order marked as delivered! Customer has been notified.";
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred while marking the order as delivered.";
            }

            return RedirectToAction(nameof(Details), new { id });
        }
    }
} 