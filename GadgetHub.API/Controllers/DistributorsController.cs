using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;
using GadgetHub.Shared.DTOs;

namespace GadgetHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DistributorsController : ControllerBase
    {
        private readonly GadgetHubDbContext _context;

        public DistributorsController(GadgetHubDbContext context)
        {
            _context = context;
        }

        // GET: api/Distributors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<DistributorDto>>> GetDistributors()
        {
            var distributors = await _context.Distributors
                .Where(d => d.IsActive)
                .Select(d => new DistributorDto
                {
                    Id = d.Id,
                    Name = d.Name,
                    Email = d.Email,
                    Phone = d.Phone,
                    Address = d.Address,
                    City = d.City,
                    PostalCode = d.PostalCode,
                    Country = d.Country,
                    ContactPerson = d.ContactPerson,
                    IsActive = d.IsActive
                })
                .OrderBy(d => d.Name)
                .ToListAsync();

            return Ok(distributors);
        }

        // GET: api/Distributors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<DistributorDto>> GetDistributor(int id)
        {
            var distributor = await _context.Distributors.FindAsync(id);

            if (distributor == null || !distributor.IsActive)
            {
                return NotFound();
            }

            var distributorDto = new DistributorDto
            {
                Id = distributor.Id,
                Name = distributor.Name,
                Email = distributor.Email,
                Phone = distributor.Phone,
                Address = distributor.Address,
                City = distributor.City,
                PostalCode = distributor.PostalCode,
                Country = distributor.Country,
                ContactPerson = distributor.ContactPerson,
                IsActive = distributor.IsActive
            };

            return Ok(distributorDto);
        }

        // POST: api/Distributors
        [HttpPost]
        public async Task<ActionResult<DistributorDto>> CreateDistributor(CreateDistributorDto createDistributorDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Check if email already exists
            var existingDistributor = await _context.Distributors
                .FirstOrDefaultAsync(d => d.Email == createDistributorDto.Email);
            
            if (existingDistributor != null)
            {
                return BadRequest("A distributor with this email already exists");
            }

            var distributor = new Distributor
            {
                Name = createDistributorDto.Name,
                Email = createDistributorDto.Email,
                Phone = createDistributorDto.Phone,
                Address = createDistributorDto.Address,
                City = createDistributorDto.City,
                PostalCode = createDistributorDto.PostalCode,
                Country = createDistributorDto.Country,
                ContactPerson = createDistributorDto.ContactPerson,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Distributors.Add(distributor);
            await _context.SaveChangesAsync();

            var distributorDto = new DistributorDto
            {
                Id = distributor.Id,
                Name = distributor.Name,
                Email = distributor.Email,
                Phone = distributor.Phone,
                Address = distributor.Address,
                City = distributor.City,
                PostalCode = distributor.PostalCode,
                Country = distributor.Country,
                ContactPerson = distributor.ContactPerson,
                IsActive = distributor.IsActive
            };

            return CreatedAtAction(nameof(GetDistributor), new { id = distributor.Id }, distributorDto);
        }

        // PUT: api/Distributors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDistributor(int id, UpdateDistributorDto updateDistributorDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var distributor = await _context.Distributors.FindAsync(id);
            if (distributor == null)
            {
                return NotFound();
            }

            // Check if email already exists for another distributor
            var existingDistributor = await _context.Distributors
                .FirstOrDefaultAsync(d => d.Email == updateDistributorDto.Email && d.Id != id);
            
            if (existingDistributor != null)
            {
                return BadRequest("A distributor with this email already exists");
            }

            distributor.Name = updateDistributorDto.Name;
            distributor.Email = updateDistributorDto.Email;
            distributor.Phone = updateDistributorDto.Phone;
            distributor.Address = updateDistributorDto.Address;
            distributor.City = updateDistributorDto.City;
            distributor.PostalCode = updateDistributorDto.PostalCode;
            distributor.Country = updateDistributorDto.Country;
            distributor.ContactPerson = updateDistributorDto.ContactPerson;
            distributor.IsActive = updateDistributorDto.IsActive;
            distributor.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DistributorExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/Distributors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDistributor(int id)
        {
            var distributor = await _context.Distributors.FindAsync(id);
            if (distributor == null)
            {
                return NotFound();
            }

            // Soft delete
            distributor.IsActive = false;
            distributor.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/Distributors/5/products
        [HttpGet("{id}/products")]
        public async Task<ActionResult<IEnumerable<DistributorProductDto>>> GetDistributorProducts(int id)
        {
            var distributorProducts = await _context.DistributorProducts
                .Include(dp => dp.Product)
                .Where(dp => dp.DistributorId == id && dp.Product.IsActive)
                .Select(dp => new DistributorProductDto
                {
                    Id = dp.Id,
                    DistributorId = dp.DistributorId,
                    ProductId = dp.ProductId,
                    ProductName = dp.Product.Name,
                    Price = dp.Price,
                    StockQuantity = dp.StockQuantity,
                    MinOrderQuantity = dp.MinOrderQuantity,
                    EstimatedDeliveryDays = dp.EstimatedDeliveryDays,
                    IsAvailable = dp.IsAvailable,
                    LastUpdated = dp.LastUpdated
                })
                .OrderBy(dp => dp.ProductName)
                .ToListAsync();

            return Ok(distributorProducts);
        }

        // POST: api/Distributors/5/products
        [HttpPost("{id}/products")]
        public async Task<ActionResult<DistributorProductDto>> AddDistributorProduct(int id, CreateDistributorProductDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate distributor exists
            var distributor = await _context.Distributors.FindAsync(id);
            if (distributor == null || !distributor.IsActive)
            {
                return NotFound("Distributor not found");
            }

            // Validate product exists
            var product = await _context.Products.FindAsync(createDto.ProductId);
            if (product == null || !product.IsActive)
            {
                return BadRequest("Product not found or inactive");
            }

            // Check if distributor product already exists
            var existingDistributorProduct = await _context.DistributorProducts
                .FirstOrDefaultAsync(dp => dp.DistributorId == id && dp.ProductId == createDto.ProductId);
            
            if (existingDistributorProduct != null)
            {
                return BadRequest("This product is already associated with this distributor");
            }

            var distributorProduct = new DistributorProduct
            {
                DistributorId = id,
                ProductId = createDto.ProductId,
                Price = createDto.Price,
                StockQuantity = createDto.StockQuantity,
                MinOrderQuantity = createDto.MinOrderQuantity,
                EstimatedDeliveryDays = createDto.EstimatedDeliveryDays,
                IsAvailable = true,
                CreatedAt = DateTime.UtcNow,
                LastUpdated = DateTime.UtcNow
            };

            _context.DistributorProducts.Add(distributorProduct);
            await _context.SaveChangesAsync();

            var distributorProductDto = new DistributorProductDto
            {
                Id = distributorProduct.Id,
                DistributorId = distributorProduct.DistributorId,
                ProductId = distributorProduct.ProductId,
                ProductName = product.Name,
                Price = distributorProduct.Price,
                StockQuantity = distributorProduct.StockQuantity,
                MinOrderQuantity = distributorProduct.MinOrderQuantity,
                EstimatedDeliveryDays = distributorProduct.EstimatedDeliveryDays,
                IsAvailable = distributorProduct.IsAvailable,
                LastUpdated = distributorProduct.LastUpdated
            };

            return CreatedAtAction(nameof(GetDistributorProducts), new { id = id }, distributorProductDto);
        }

        // PUT: api/Distributors/5/products/10
        [HttpPut("{distributorId}/products/{productId}")]
        public async Task<IActionResult> UpdateDistributorProduct(int distributorId, int productId, UpdateDistributorProductDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var distributorProduct = await _context.DistributorProducts
                .FirstOrDefaultAsync(dp => dp.DistributorId == distributorId && dp.ProductId == productId);

            if (distributorProduct == null)
            {
                return NotFound();
            }

            distributorProduct.Price = updateDto.Price;
            distributorProduct.StockQuantity = updateDto.StockQuantity;
            distributorProduct.MinOrderQuantity = updateDto.MinOrderQuantity;
            distributorProduct.EstimatedDeliveryDays = updateDto.EstimatedDeliveryDays;
            distributorProduct.IsAvailable = updateDto.IsAvailable;
            distributorProduct.LastUpdated = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/Distributors/5/products/10
        [HttpDelete("{distributorId}/products/{productId}")]
        public async Task<IActionResult> RemoveDistributorProduct(int distributorId, int productId)
        {
            var distributorProduct = await _context.DistributorProducts
                .FirstOrDefaultAsync(dp => dp.DistributorId == distributorId && dp.ProductId == productId);

            if (distributorProduct == null)
            {
                return NotFound();
            }

            _context.DistributorProducts.Remove(distributorProduct);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DistributorExists(int id)
        {
            return _context.Distributors.Any(e => e.Id == id);
        }
    }
}