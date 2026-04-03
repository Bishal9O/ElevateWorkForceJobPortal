using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceJobPortal.Data;
using ElevateWorkForceJobPortal.Models;

namespace ElevateWorkForceJobPortal.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Dashboard/Company - Company Dashboard
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> Company()
        {
            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (company == null)
            {
                return RedirectToAction("CreateProfile", "Company");
            }

            var jobs = await _context.Jobs
                .Where(j => j.CompanyId == company.CompanyId)
                .Include(j => j.Applications)
                .ThenInclude(a => a.JobSeeker)
                .ThenInclude(js => js.User)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();

            ViewBag.Company = company;
            return View(jobs);
        }

        // GET: Dashboard/JobApplications/5 - View applications for a specific job
        [Authorize(Roles = "Company")]
        public async Task<IActionResult> JobApplications(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.Company)
                .Include(j => j.Applications)
                .ThenInclude(a => a.JobSeeker)
                .ThenInclude(js => js.User)
                .FirstOrDefaultAsync(j => j.JobId == id);

            if (job == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (job.CompanyId != company.CompanyId)
            {
                return Forbid();
            }

            return View(job);
        }

        // POST: Dashboard/UpdateApplicationStatus
        [HttpPost]
        [Authorize(Roles = "Company")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateApplicationStatus(int applicationId, string status)
        {
            var application = await _context.Applications
                .Include(a => a.Job)
                .FirstOrDefaultAsync(a => a.ApplicationId == applicationId);

            if (application == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.UserId == user.Id);

            if (application.Job.CompanyId != company.CompanyId)
            {
                return Forbid();
            }

            application.Status = status;
            application.ReviewedDate = DateTime.Now;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Application status updated successfully!";
            return RedirectToAction("JobApplications", new { id = application.JobId });
        }

        // GET: Dashboard/Admin - Admin Dashboard
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Admin()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var totalJobSeekers = await _context.JobSeekers.CountAsync();
            var totalCompanies = await _context.Companies.CountAsync();
            var totalJobs = await _context.Jobs.CountAsync();
            var totalApplications = await _context.Applications.CountAsync();
            var activeJobs = await _context.Jobs.CountAsync(j => j.IsActive && j.Deadline > DateTime.Now);
            var pendingApplications = await _context.Applications.CountAsync(a => a.Status == "Pending");

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalJobSeekers = totalJobSeekers;
            ViewBag.TotalCompanies = totalCompanies;
            ViewBag.TotalJobs = totalJobs;
            ViewBag.TotalApplications = totalApplications;
            ViewBag.ActiveJobs = activeJobs;
            ViewBag.PendingApplications = pendingApplications;

            return View();
        }

        // GET: Dashboard/ManageUsers
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageUsers()
        {
            var users = await _userManager.Users.ToListAsync();
            var userRoles = new Dictionary<string, IList<string>>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userRoles[user.Id] = roles;
            }

            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        // POST: Dashboard/ToggleUserStatus
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user != null)
            {
                user.IsActive = !user.IsActive;
                await _userManager.UpdateAsync(user);
                TempData["Success"] = $"User {user.Email} has been {(user.IsActive ? "activated" : "deactivated")}.";
            }
            return RedirectToAction("ManageUsers");
        }

        // GET: Dashboard/ManageJobs
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ManageJobs()
        {
            var jobs = await _context.Jobs
                .Include(j => j.Company)
                .ThenInclude(c => c.User)
                .OrderByDescending(j => j.PostedDate)
                .ToListAsync();
            return View(jobs);
        }

        // POST: Dashboard/ToggleJobStatus
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleJobStatus(int jobId)
        {
            var job = await _context.Jobs.FindAsync(jobId);
            if (job != null)
            {
                job.IsActive = !job.IsActive;
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Job '{job.Title}' has been {(job.IsActive ? "activated" : "deactivated")}.";
            }
            return RedirectToAction("ManageJobs");
        }

        // GET: Dashboard/SystemReports
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> SystemReports()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var totalJobs = await _context.Jobs.CountAsync();
            var totalApplications = await _context.Applications.CountAsync();
            var jobsByType = await _context.Jobs
                .GroupBy(j => j.JobType)
                .Select(g => new { JobType = g.Key, Count = g.Count() })
                .ToListAsync();
            var applicationsByStatus = await _context.Applications
                .GroupBy(a => a.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToListAsync();
            var recentUsers = await _userManager.Users
                .OrderByDescending(u => u.CreatedAt)
                .Take(10)
                .ToListAsync();
            var recentJobs = await _context.Jobs
                .Include(j => j.Company)
                .OrderByDescending(j => j.PostedDate)
                .Take(10)
                .ToListAsync();

            ViewBag.TotalUsers = totalUsers;
            ViewBag.TotalJobs = totalJobs;
            ViewBag.TotalApplications = totalApplications;
            ViewBag.JobsByType = jobsByType;
            ViewBag.ApplicationsByStatus = applicationsByStatus;
            ViewBag.RecentUsers = recentUsers;
            ViewBag.RecentJobs = recentJobs;

            return View();
        }
    }
}