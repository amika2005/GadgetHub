using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly GadgetHubDbContext _context;

        public OrdersController(GadgetHubDbContext context)
        {
            _context = context;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderSummaryDto>>> GetOrders()
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    OrderDate = o.OrderDate,
                    ItemCount = o.OrderItems.Count
                })
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return Ok(orders);
        }

        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrder(int id)
        {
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

            var orderDto = new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                CustomerId = order.CustomerId,
                DistributorId = order.DistributorId,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                OrderDate = order.OrderDate,
                EstimatedDeliveryDate = order.EstimatedDeliveryDate,
                ActualDeliveryDate = order.ActualDeliveryDate,
                Notes = order.Notes,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                Customer = new CustomerDto
                {
                    Id = order.Customer.Id,
                    FirstName = order.Customer.FirstName,
                    LastName = order.Customer.LastName,
                    Email = order.Customer.Email,
                    Phone = order.Customer.Phone,
                    Address = order.Customer.Address,
                    City = order.Customer.City,
                    PostalCode = order.Customer.PostalCode,
                    Country = order.Customer.Country,
                    IsActive = order.Customer.IsActive
                },
                Distributor = order.Distributor != null ? new DistributorDto
                {
                    Id = order.Distributor.Id,
                    Name = order.Distributor.Name,
                    Email = order.Distributor.Email,
                    Phone = order.Distributor.Phone,
                    Address = order.Distributor.Address,
                    City = order.Distributor.City,
                    PostalCode = order.Distributor.PostalCode,
                    Country = order.Distributor.Country,
                    ContactPerson = order.Distributor.ContactPerson,
                    IsActive = order.Distributor.IsActive
                } : null,
                OrderItems = order.OrderItems.Select(oi => new OrderItemDto
                {
                    Id = oi.Id,
                    OrderId = oi.OrderId,
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice,
                    TotalPrice = oi.TotalPrice,
                    Product = new ProductDto
                    {
                        Id = oi.Product.Id,
                        Name = oi.Product.Name,
                        Description = oi.Product.Description,
                        Category = oi.Product.Category,
                        Brand = oi.Product.Brand,
                        BasePrice = oi.Product.BasePrice,
                        DistributorPrice = oi.Product.DistributorPrice,
                        StockQuantity = oi.Product.StockQuantity,
                        ImageUrl = oi.Product.ImageUrl,
                        IsActive = oi.Product.IsActive
                    }
                }).ToList()
            };

            return Ok(orderDto);
        }

        // POST: api/Orders
        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder(CreateOrderDto createOrderDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate customer exists
            var customer = await _context.Customers.FindAsync(createOrderDto.CustomerId);
            if (customer == null)
            {
                return BadRequest("Customer not found");
            }

            // Validate products exist and calculate prices
            var productIds = createOrderDto.OrderItems.Select(oi => oi.ProductId).ToList();
            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id) && p.IsActive)
                .ToListAsync();

            if (products.Count != productIds.Count)
            {
                return BadRequest("One or more products not found or inactive");
            }

            // Generate order number
            var orderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(1000, 9999)}";

            var order = new Order
            {
                OrderNumber = orderNumber,
                CustomerId = createOrderDto.CustomerId,
                Status = createOrderDto.Status,
                TotalAmount = createOrderDto.TotalAmount,
                Notes = createOrderDto.Notes,
                OrderDate = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Create order items
            foreach (var itemDto in createOrderDto.OrderItems)
            {
                var product = products.First(p => p.Id == itemDto.ProductId);
                
                var orderItem = new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    Quantity = itemDto.Quantity,
                    UnitPrice = itemDto.UnitPrice,
                    TotalPrice = itemDto.TotalPrice,
                    CreatedAt = DateTime.UtcNow
                };

                order.OrderItems.Add(orderItem);
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Return the created order
            return await GetOrder(order.Id);
        }

        // PUT: api/Orders/5/status
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] OrderStatus status)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;
            order.UpdatedAt = DateTime.UtcNow;

            // Set delivery dates based on status
            if (status == OrderStatus.Shipped && order.EstimatedDeliveryDate == null)
            {
                order.EstimatedDeliveryDate = DateTime.UtcNow.AddDays(3); // Default 3 days
            }
            else if (status == OrderStatus.Delivered)
            {
                order.ActualDeliveryDate = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // PUT: api/Orders/5/distributor
        [HttpPut("{id}/distributor")]
        public async Task<IActionResult> AssignDistributor(int id, [FromBody] int distributorId)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            var distributor = await _context.Distributors.FindAsync(distributorId);
            if (distributor == null)
            {
                return BadRequest("Distributor not found");
            }

            order.DistributorId = distributorId;
            order.Status = OrderStatus.Placed;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // GET: api/Orders/customer/5
        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<IEnumerable<OrderSummaryDto>>> GetCustomerOrders(int customerId)
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .Where(o => o.CustomerId == customerId)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    OrderDate = o.OrderDate,
                    ItemCount = o.OrderItems.Count
                })
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return Ok(orders);
        }

        // GET: api/Orders/distributor/5
        [HttpGet("distributor/{distributorId}")]
        public async Task<ActionResult<IEnumerable<OrderSummaryDto>>> GetDistributorOrders(int distributorId)
        {
            var orders = await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                .Where(o => o.DistributorId == distributorId)
                .Select(o => new OrderSummaryDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = o.Customer.FirstName + " " + o.Customer.LastName,
                    Status = o.Status,
                    TotalAmount = o.TotalAmount,
                    OrderDate = o.OrderDate,
                    ItemCount = o.OrderItems.Count
                })
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return Ok(orders);
        }
    }
}