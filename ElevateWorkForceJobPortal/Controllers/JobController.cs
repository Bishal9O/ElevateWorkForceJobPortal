using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceJobPortal.Data;
using ElevateWorkForceJobPortal.Models;
using Microsoft.AspNetCore.Identity;

namespace ElevateWorkForceJobPortal.Controllers
{
    public class JobController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public JobController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Job/Index - List all jobs
        public async Task<IActionResult> Index(int page = 1, string search = "")
        {
            int pageSize = 10;
            var query = _context.Jobs.Include(j => j.Company).Where(j => j.IsActive && j.Deadline > DateTime.Now);

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(j => j.Title.Contains(search) || j.Location.Contains(search));
            }

            var totalJobs = await query.CountAsync();
            var jobs = await query
                .OrderByDescending(j => j.PostedDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling(totalJobs / (double)pageSize);
            ViewBag.Search = search;

            return View(jobs);
        }

        // GET: Job/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                return NotFound();
            }

            job.ViewsCount++;
            await _context.SaveChangesAsync();

            return View(job);
        }

        // GET: Job/Create
        [Authorize(Roles = "Company")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Job/Create
        [HttpPost]
        [Authorize(Roles = "Company")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Job job)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                var company = await _context.Companies.FirstOrDefaultAsync(c => c.UserId == user.Id);

                if (company == null)
                {
                    return BadRequest("Company profile not found");
                }

                job.CompanyId = company.CompanyId;
                job.PostedDate = DateTime.Now;
                job.IsActive = true;

                _context.Add(job);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(job);
        }
    }
}