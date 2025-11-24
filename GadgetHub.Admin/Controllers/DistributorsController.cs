using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;

namespace GadgetHub.Admin.Controllers
{
    public class DistributorsController : Controller
    {
        private readonly GadgetHubDbContext _context;

        public DistributorsController(GadgetHubDbContext context)
        {
            _context = context;
        }

        // GET: Distributors
        public async Task<IActionResult> Index()
        {
            var distributors = await _context.Distributors
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .ToListAsync();

            return View(distributors);
        }

        // GET: Distributors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Distributors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Email,Phone,Address,City,PostalCode,Country,ContactPerson")] Distributor distributor)
        {
            if (ModelState.IsValid)
            {
                // Check if email already exists
                var existingDistributor = await _context.Distributors
                    .FirstOrDefaultAsync(d => d.Email == distributor.Email);
                
                if (existingDistributor != null)
                {
                    ModelState.AddModelError("Email", "A distributor with this email already exists");
                    return View(distributor);
                }

                distributor.IsActive = true;
                distributor.CreatedAt = DateTime.UtcNow;
                distributor.UpdatedAt = DateTime.UtcNow;

                _context.Add(distributor);
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Distributor created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(distributor);
        }

        // GET: Distributors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distributor = await _context.Distributors.FindAsync(id);
            if (distributor == null || !distributor.IsActive)
            {
                return NotFound();
            }
            return View(distributor);
        }

        // POST: Distributors/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Phone,Address,City,PostalCode,Country,ContactPerson")] Distributor distributor)
        {
            if (id != distributor.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var existingDistributor = await _context.Distributors.FindAsync(id);
                    if (existingDistributor == null)
                    {
                        return NotFound();
                    }

                    // Check if email already exists for another distributor
                    var emailExists = await _context.Distributors
                        .FirstOrDefaultAsync(d => d.Email == distributor.Email && d.Id != id);
                    
                    if (emailExists != null)
                    {
                        ModelState.AddModelError("Email", "A distributor with this email already exists");
                        return View(distributor);
                    }

                    existingDistributor.Name = distributor.Name;
                    existingDistributor.Email = distributor.Email;
                    existingDistributor.Phone = distributor.Phone;
                    existingDistributor.Address = distributor.Address;
                    existingDistributor.City = distributor.City;
                    existingDistributor.PostalCode = distributor.PostalCode;
                    existingDistributor.Country = distributor.Country;
                    existingDistributor.ContactPerson = distributor.ContactPerson;
                    existingDistributor.UpdatedAt = DateTime.UtcNow;

                    await _context.SaveChangesAsync();
                    
                    TempData["Success"] = "Distributor updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DistributorExists(distributor.Id))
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
            return View(distributor);
        }

        // GET: Distributors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var distributor = await _context.Distributors
                .Include(d => d.Orders)
                .Include(d => d.Quotations)
                .FirstOrDefaultAsync(d => d.Id == id && d.IsActive);

            if (distributor == null)
            {
                return NotFound();
            }

            return View(distributor);
        }

        // POST: Distributors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var distributor = await _context.Distributors.FindAsync(id);
            if (distributor != null)
            {
                distributor.IsActive = false;
                distributor.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                
                TempData["Success"] = "Distributor deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DistributorExists(int id)
        {
            return _context.Distributors.Any(e => e.Id == id);
        }
    }
} 