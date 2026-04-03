using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using ElevateWorkForceJobPortal.Data;
using ElevateWorkForceJobPortal.Models;
using Microsoft.AspNetCore.Identity;

namespace ElevateWorkForceJobPortal.Controllers
{
    [Authorize(Roles = "JobSeeker")]
    public class ApplicationController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public ApplicationController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Application/Apply/5
        public async Task<IActionResult> Apply(int jobId)
        {
            var job = await _context.Jobs
                .Include(j => j.Company)
                .FirstOrDefaultAsync(j => j.JobId == jobId);

            if (job == null)
            {
                return NotFound();
            }

            ViewBag.Job = job;
            return View();
        }

        // POST: Application/Apply
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(int jobId, string CoverLetter)
        {
            var user = await _userManager.GetUserAsync(User);
            var jobSeeker = await _context.JobSeekers
                .FirstOrDefaultAsync(js => js.UserId == user.Id);

            if (jobSeeker == null)
            {
                jobSeeker = new JobSeeker
                {
                    UserId = user.Id,
                    Skills = "",
                    YearsExperience = 0,
                    Education = "",
                    Location = ""
                };
                _context.JobSeekers.Add(jobSeeker);
                await _context.SaveChangesAsync();
            }

            // Check if already applied
            var existing = await _context.Applications
                .FirstOrDefaultAsync(a => a.JobId == jobId && a.JobSeekerId == jobSeeker.SeekerId);

            if (existing != null)
            {
                TempData["Error"] = "You have already applied for this job.";
                return RedirectToAction("Details", "Job", new { id = jobId });
            }

            var application = new Application
            {
                JobId = jobId,
                JobSeekerId = jobSeeker.SeekerId,
                AppliedDate = DateTime.Now,
                Status = "Pending",
                CoverLetter = CoverLetter
            };

            _context.Applications.Add(application);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your application has been submitted successfully!";
            return RedirectToAction("MyApplications");
        }

        // GET: Application/MyApplications
        public async Task<IActionResult> MyApplications()
        {
            var user = await _userManager.GetUserAsync(User);
            var jobSeeker = await _context.JobSeekers
                .FirstOrDefaultAsync(js => js.UserId == user.Id);

            if (jobSeeker == null)
            {
                return View(new List<Application>());
            }

            var applications = await _context.Applications
                .Include(a => a.Job)
                    .ThenInclude(j => j.Company)
                .Where(a => a.JobSeekerId == jobSeeker.SeekerId)
                .OrderByDescending(a => a.AppliedDate)
                .ToListAsync();

            return View(applications);
        }
    }
}