using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GadgetHub.Shared.Data;
using GadgetHub.Shared.Models;

namespace GadgetHub.Distributor.Controllers
{
    public class AccountController : Controller
    {
        private readonly GadgetHubDbContext _context;

        public AccountController(GadgetHubDbContext context)
        {
            _context = context;
        }

        // GET: Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                TempData["Error"] = "Please enter both email and password.";
                return View();
            }

            try
            {
                var distributor = await _context.Distributors
                    .FirstOrDefaultAsync(d => d.Email == email && d.Password == password && d.IsActive);

                if (distributor == null)
                {
                    TempData["Error"] = "Invalid email or password.";
                    return View();
                }

                // Store distributor info in session
                HttpContext.Session.SetString("DistributorId", distributor.Id.ToString());
                HttpContext.Session.SetString("DistributorName", distributor.Name);
                HttpContext.Session.SetString("DistributorEmail", distributor.Email);

                TempData["Success"] = $"Welcome back, {distributor.Name}!";
                return RedirectToAction("Index", "Home");
            }
            catch (Exception)
            {
                TempData["Error"] = "An error occurred during login. Please try again.";
                return View();
            }
        }

        // GET: Account/Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Success"] = "You have been logged out successfully.";
            return RedirectToAction("Login");
        }
    }
} 