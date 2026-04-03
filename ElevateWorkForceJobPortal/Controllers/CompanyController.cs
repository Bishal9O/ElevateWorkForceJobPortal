using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceJobPortal.Data;
using ElevateWorkForceJobPortal.Models;
using Microsoft.AspNetCore.Identity;

namespace ElevateWorkForceJobPortal.Controllers
{
    [Authorize(Roles = "Company")]
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public CompanyController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Company/CreateProfile
        public IActionResult CreateProfile()
        {
            return View();
        }

        // POST: Company/CreateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfile(Company company)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                company.UserId = user.Id;
                company.IsVerified = true;

                _context.Companies.Add(company);
                await _context.SaveChangesAsync();

                return RedirectToAction("Company", "Dashboard");
            }
            return View(company);
        }
    }
}