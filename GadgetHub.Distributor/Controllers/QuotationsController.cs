using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;

namespace GadgetHub.Distributor.Controllers
{
    public class QuotationsController : Controller
    {
        private readonly GadgetHubDbContext _context;

        public QuotationsController(GadgetHubDbContext context)
        {
            _context = context;
        }

        // GET: Quotations
        public async Task<IActionResult> Index()
        {
            var distributorId = HttpContext.Session.GetString("DistributorId");
            if (string.IsNullOrEmpty(distributorId))
            {
                return RedirectToAction("Login", "Account");
            }

            var distributorIdInt = int.Parse(distributorId);

            // Get quotation requests that were sent to this distributor
            var quotationRequests = await _context.QuotationRequests
                .Include(qr => qr.Order)
                .ThenInclude(o => o.Customer)
                .Include(qr => qr.Order)
                .ThenInclude(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(qr => qr.Distributor)
                .Where(qr => qr.DistributorId == distributorIdInt && qr.Status == QuotationStatus.Requested)
                .OrderByDescending(qr => qr.RequestDate)
                .ToListAsync();

            // Get existing quotations created by this distributor
            var quotations = await _context.Quotations
                .Include(q => q.Order)
                .ThenInclude(o => o.Customer)
                .Include(q => q.Distributor)
                .Where(q => q.DistributorId == distributorIdInt)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            ViewBag.QuotationRequests = quotationRequests;
            ViewBag.Quotations = quotations;

            return View();
        }

        // GET: Quotations/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quotation = await _context.Quotations
                .Include(q => q.Order)
                .ThenInclude(o => o.Customer)
                .Include(q => q.Distributor)
                .Include(q => q.QuotationItems)
                .ThenInclude(qi => qi.Product)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quotation == null)
            {
                return NotFound();
            }

            return View(quotation);
        }

        // GET: Quotations/Create
        public async Task<IActionResult> Create(int? quotationRequestId)
        {
            if (quotationRequestId == null)
            {
                return NotFound();
            }

            var quotationRequest = await _context.QuotationRequests
                .Include(qr => qr.Order)
                .ThenInclude(o => o.Customer)
                .Include(qr => qr.Order)
                .ThenInclude(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(qr => qr.Distributor)
                .FirstOrDefaultAsync(qr => qr.Id == quotationRequestId);

            if (quotationRequest == null)
            {
                return NotFound();
            }

            ViewBag.QuotationRequest = quotationRequest;
            ViewBag.Order = quotationRequest.Order;
            ViewBag.Distributor = quotationRequest.Distributor;

            return View();
        }

        // POST: Quotations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int quotationRequestId, [Bind("Notes")] Quotation quotation)
        {
            var quotationRequest = await _context.QuotationRequests
                .Include(qr => qr.Order)
                .ThenInclude(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(qr => qr.Distributor)
                .FirstOrDefaultAsync(qr => qr.Id == quotationRequestId);

            if (quotationRequest == null)
            {
                TempData["Error"] = "Quotation request not found.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    quotation.OrderId = quotationRequest.OrderId;
                    quotation.DistributorId = quotationRequest.DistributorId;
                    quotation.QuotationNumber = $"QT-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8)}";
                    quotation.Status = QuotationStatus.Submitted;
                    quotation.CreatedAt = DateTime.UtcNow;
                    quotation.UpdatedAt = DateTime.UtcNow;
                    quotation.SubmittedDate = DateTime.UtcNow;

                    // Calculate total amount
                    quotation.TotalAmount = quotationRequest.Order.OrderItems.Sum(oi => oi.TotalPrice);

                    _context.Add(quotation);
                    await _context.SaveChangesAsync();

                    // Create quotation items
                    foreach (var orderItem in quotationRequest.Order.OrderItems)
                    {
                        var quotationItem = new QuotationItem
                        {
                            QuotationId = quotation.Id,
                            ProductId = orderItem.ProductId,
                            RequestedQuantity = orderItem.Quantity,
                            AvailableQuantity = orderItem.Product.StockQuantity,
                            UnitPrice = orderItem.UnitPrice,
                            TotalPrice = orderItem.TotalPrice,
                            EstimatedDeliveryDays = 7, // Default delivery time
                            Notes = $"Quoted for {orderItem.Product.Name}",
                            CreatedAt = DateTime.UtcNow
                        };

                        _context.Add(quotationItem);
                    }

                    // Update quotation request status
                    quotationRequest.Status = QuotationStatus.Submitted;
                    quotationRequest.ResponseDate = DateTime.UtcNow;
                    quotationRequest.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();

                    // Success message with green styling
                    TempData["Success"] = $"✅ Quotation {quotation.QuotationNumber} submitted successfully! The customer will be notified of your quote.";
                }
                catch (Exception ex)
                {
                    TempData["Error"] = $"❌ An error occurred while submitting the quotation: {ex.Message}";
                }

                return RedirectToAction(nameof(Index));
            }

            ViewBag.QuotationRequest = quotationRequest;
            ViewBag.Order = quotationRequest.Order;
            ViewBag.Distributor = quotationRequest.Distributor;
            return View(quotation);
        }

        // GET: Quotations/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var quotation = await _context.Quotations
                .Include(q => q.QuotationItems)
                .ThenInclude(qi => qi.Product)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quotation == null)
            {
                return NotFound();
            }

            return View(quotation);
        }

        // POST: Quotations/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Status,Notes")] Quotation quotation)
        {
            if (id != quotation.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingQuotation = await _context.Quotations.FindAsync(id);
                    if (existingQuotation == null)
                    {
                        return NotFound();
                    }

                    existingQuotation.Status = quotation.Status;
                    existingQuotation.Notes = quotation.Notes;
                    existingQuotation.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Quotation updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!QuotationExists(quotation.Id))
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
            return View(quotation);
        }

        private bool QuotationExists(int id)
        {
            return _context.Quotations.Any(e => e.Id == id);
        }
    }
} 