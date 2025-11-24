using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuotationsController : ControllerBase
    {
        private readonly GadgetHubDbContext _context;

        public QuotationsController(GadgetHubDbContext context)
        {
            _context = context;
        }

        // POST: api/Quotations/request
        [HttpPost("request")]
        public async Task<ActionResult> RequestQuotations(CreateQuotationRequestDto requestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate order exists
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o => o.Id == requestDto.OrderId);

            if (order == null)
            {
                return BadRequest("Order not found");
            }

            // Validate distributors exist
            var distributors = await _context.Distributors
                .Where(d => requestDto.DistributorIds.Contains(d.Id) && d.IsActive)
                .ToListAsync();

            if (distributors.Count != requestDto.DistributorIds.Count)
            {
                return BadRequest("One or more distributors not found or inactive");
            }

            // Create quotation requests for each distributor
            var quotations = new List<Quotation>();
            foreach (var distributor in distributors)
            {
                var quotationNumber = $"QUO-{DateTime.UtcNow:yyyyMMdd}-{distributor.Id}-{Random.Shared.Next(100, 999)}";
                
                var quotation = new Quotation
                {
                    QuotationNumber = quotationNumber,
                    OrderId = order.Id,
                    DistributorId = distributor.Id,
                    Status = QuotationStatus.Requested,
                    RequestedDate = DateTime.UtcNow,
                    ExpiryDate = DateTime.UtcNow.AddDays(7), // 7 days to respond
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // Create quotation items based on order items
                foreach (var orderItem in order.OrderItems)
                {
                    var quotationItem = new QuotationItem
                    {
                        ProductId = orderItem.ProductId,
                        RequestedQuantity = orderItem.Quantity,
                        AvailableQuantity = 0, // To be filled by distributor
                        UnitPrice = 0, // To be filled by distributor
                        TotalPrice = 0, // To be calculated
                        EstimatedDeliveryDays = 0, // To be filled by distributor
                        CreatedAt = DateTime.UtcNow
                    };

                    quotation.QuotationItems.Add(quotationItem);
                }

                quotations.Add(quotation);
            }

            _context.Quotations.AddRange(quotations);
            
            // Update order status
            order.Status = OrderStatus.PendingQuotation;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { Message = $"Quotation requests sent to {distributors.Count} distributors", QuotationIds = quotations.Select(q => q.Id).ToList() });
        }

        // GET: api/Quotations/distributor/5/pending
        [HttpGet("distributor/{distributorId}/pending")]
        public async Task<ActionResult<IEnumerable<QuotationDto>>> GetPendingQuotations(int distributorId)
        {
            var quotations = await _context.Quotations
                .Include(q => q.Order)
                    .ThenInclude(o => o.Customer)
                .Include(q => q.QuotationItems)
                    .ThenInclude(qi => qi.Product)
                .Where(q => q.DistributorId == distributorId && 
                           (q.Status == QuotationStatus.Requested || q.Status == QuotationStatus.Pending))
                .Select(q => new QuotationDto
                {
                    Id = q.Id,
                    QuotationNumber = q.QuotationNumber,
                    OrderId = q.OrderId,
                    OrderNumber = q.Order.OrderNumber,
                    DistributorId = q.DistributorId,
                    Status = q.Status,
                    TotalAmount = q.TotalAmount,
                    RequestedDate = q.RequestedDate,
                    SubmittedDate = q.SubmittedDate,
                    ExpiryDate = q.ExpiryDate,
                    EstimatedDeliveryDays = q.EstimatedDeliveryDays,
                    Notes = q.Notes,
                    QuotationItems = q.QuotationItems.Select(qi => new QuotationItemDto
                    {
                        Id = qi.Id,
                        ProductId = qi.ProductId,
                        ProductName = qi.Product.Name,
                        RequestedQuantity = qi.RequestedQuantity,
                        AvailableQuantity = qi.AvailableQuantity,
                        UnitPrice = qi.UnitPrice,
                        TotalPrice = qi.TotalPrice,
                        EstimatedDeliveryDays = qi.EstimatedDeliveryDays,
                        Notes = qi.Notes
                    }).ToList()
                })
                .OrderBy(q => q.ExpiryDate)
                .ToListAsync();

            return Ok(quotations);
        }

        // POST: api/Quotations/submit
        [HttpPost("submit")]
        public async Task<ActionResult> SubmitQuotation(SubmitQuotationDto submitDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var quotation = await _context.Quotations
                .Include(q => q.QuotationItems)
                .FirstOrDefaultAsync(q => q.Id == submitDto.QuotationId);

            if (quotation == null)
            {
                return NotFound("Quotation not found");
            }

            if (quotation.Status != QuotationStatus.Requested && quotation.Status != QuotationStatus.Pending)
            {
                return BadRequest("Quotation cannot be modified in current status");
            }

            // Update quotation
            quotation.Status = QuotationStatus.Submitted;
            quotation.SubmittedDate = DateTime.UtcNow;
            quotation.EstimatedDeliveryDays = submitDto.EstimatedDeliveryDays;
            quotation.Notes = submitDto.Notes;
            quotation.UpdatedAt = DateTime.UtcNow;

            // Update quotation items
            decimal totalAmount = 0;
            foreach (var itemDto in submitDto.QuotationItems)
            {
                var quotationItem = quotation.QuotationItems.FirstOrDefault(qi => qi.ProductId == itemDto.ProductId);
                if (quotationItem != null)
                {
                    quotationItem.AvailableQuantity = itemDto.AvailableQuantity;
                    quotationItem.UnitPrice = itemDto.UnitPrice;
                    quotationItem.TotalPrice = itemDto.UnitPrice * Math.Min(quotationItem.RequestedQuantity, itemDto.AvailableQuantity);
                    quotationItem.EstimatedDeliveryDays = itemDto.EstimatedDeliveryDays;
                    quotationItem.Notes = itemDto.Notes;

                    totalAmount += quotationItem.TotalPrice;
                }
            }

            quotation.TotalAmount = totalAmount;

            await _context.SaveChangesAsync();

            // Check if all quotations for this order have been submitted
            var order = await _context.Orders
                .Include(o => o.Quotations)
                .FirstOrDefaultAsync(o => o.Id == quotation.OrderId);

            if (order != null)
            {
                var allSubmitted = order.Quotations.All(q => q.Status == QuotationStatus.Submitted || 
                                                            q.Status == QuotationStatus.Expired ||
                                                            q.Status == QuotationStatus.Rejected);
                if (allSubmitted)
                {
                    order.Status = OrderStatus.QuotationReceived;
                    order.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }

            return Ok(new { Message = "Quotation submitted successfully" });
        }

        // GET: api/Quotations/order/5/compare
        [HttpGet("order/{orderId}/compare")]
        public async Task<ActionResult<QuotationComparisonDto>> CompareQuotations(int orderId)
        {
            var order = await _context.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound("Order not found");
            }

            var quotations = await _context.Quotations
                .Include(q => q.Distributor)
                .Include(q => q.QuotationItems)
                    .ThenInclude(qi => qi.Product)
                .Where(q => q.OrderId == orderId && q.Status == QuotationStatus.Submitted)
                .Select(q => new QuotationDto
                {
                    Id = q.Id,
                    QuotationNumber = q.QuotationNumber,
                    OrderId = q.OrderId,
                    OrderNumber = order.OrderNumber,
                    DistributorId = q.DistributorId,
                    DistributorName = q.Distributor.Name,
                    Status = q.Status,
                    TotalAmount = q.TotalAmount,
                    RequestedDate = q.RequestedDate,
                    SubmittedDate = q.SubmittedDate,
                    ExpiryDate = q.ExpiryDate,
                    EstimatedDeliveryDays = q.EstimatedDeliveryDays,
                    Notes = q.Notes,
                    QuotationItems = q.QuotationItems.Select(qi => new QuotationItemDto
                    {
                        Id = qi.Id,
                        ProductId = qi.ProductId,
                        ProductName = qi.Product.Name,
                        RequestedQuantity = qi.RequestedQuantity,
                        AvailableQuantity = qi.AvailableQuantity,
                        UnitPrice = qi.UnitPrice,
                        TotalPrice = qi.TotalPrice,
                        EstimatedDeliveryDays = qi.EstimatedDeliveryDays,
                        Notes = qi.Notes
                    }).ToList()
                })
                .OrderBy(q => q.TotalAmount)
                .ToListAsync();

            var comparison = new QuotationComparisonDto
            {
                OrderId = orderId,
                OrderNumber = order.OrderNumber,
                Quotations = quotations
            };

            // Generate recommendation (lowest price with reasonable delivery time)
            if (quotations.Any())
            {
                var recommended = quotations
                    .Where(q => q.EstimatedDeliveryDays <= 14) // Within 2 weeks
                    .OrderBy(q => q.TotalAmount)
                    .FirstOrDefault() ?? quotations.OrderBy(q => q.TotalAmount).First();

                comparison.Recommendation = new QuotationRecommendationDto
                {
                    RecommendedQuotationId = recommended.Id,
                    RecommendedDistributorName = recommended.DistributorName,
                    TotalPrice = recommended.TotalAmount,
                    EstimatedDeliveryDays = recommended.EstimatedDeliveryDays,
                    Reason = recommended.EstimatedDeliveryDays <= 14 ? "Best price with reasonable delivery time" : "Lowest price available",
                    Alternatives = quotations.Where(q => q.Id != recommended.Id)
                        .Take(2)
                        .Select(q => new AlternativeQuotationDto
                        {
                            QuotationId = q.Id,
                            DistributorName = q.DistributorName,
                            TotalPrice = q.TotalAmount,
                            EstimatedDeliveryDays = q.EstimatedDeliveryDays,
                            Reason = q.EstimatedDeliveryDays < recommended.EstimatedDeliveryDays ? "Faster delivery" : "Alternative option"
                        }).ToList()
                };
            }

            return Ok(comparison);
        }

        // POST: api/Quotations/5/accept
        [HttpPost("{id}/accept")]
        public async Task<ActionResult> AcceptQuotation(int id)
        {
            var quotation = await _context.Quotations
                .Include(q => q.Order)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (quotation == null)
            {
                return NotFound("Quotation not found");
            }

            if (quotation.Status != QuotationStatus.Submitted)
            {
                return BadRequest("Only submitted quotations can be accepted");
            }

            // Accept this quotation
            quotation.Status = QuotationStatus.Accepted;
            quotation.UpdatedAt = DateTime.UtcNow;

            // Reject other quotations for the same order
            var otherQuotations = await _context.Quotations
                .Where(q => q.OrderId == quotation.OrderId && q.Id != id && q.Status == QuotationStatus.Submitted)
                .ToListAsync();

            foreach (var other in otherQuotations)
            {
                other.Status = QuotationStatus.Rejected;
                other.UpdatedAt = DateTime.UtcNow;
            }

            // Update order
            var order = quotation.Order;
            order.DistributorId = quotation.DistributorId;
            order.Status = OrderStatus.Placed;
            order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(quotation.EstimatedDeliveryDays);
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Quotation accepted successfully" });
        }
    }
}