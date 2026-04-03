using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using ElevateWorkForceJobPortal.Data;
using ElevateWorkForceJobPortal.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Configure Entity Framework with SQL Server
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Configure Identity with our User model
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddRazorPages();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// ========== SEED DATA ==========
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    var userManager = services.GetRequiredService<UserManager<User>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();

    // Create roles
    string[] roles = { "Admin", "Company", "JobSeeker" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // Create admin user
    var adminEmail = "admin@elevateworkforce.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new User
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "System Administrator",
            CreatedAt = DateTime.Now,
            IsActive = true
        };
        await userManager.CreateAsync(adminUser, "Admin@123");
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }

    // Create sample company and jobs if no jobs exist
    if (!context.Jobs.Any())
    {
        // Create a sample company user
        var companyEmail = "company@elevateworkforce.com";
        var companyUser = await userManager.FindByEmailAsync(companyEmail);
        if (companyUser == null)
        {
            companyUser = new User
            {
                UserName = companyEmail,
                Email = companyEmail,
                FullName = "Tech Corp Nepal",
                CreatedAt = DateTime.Now,
                IsActive = true
            };
            await userManager.CreateAsync(companyUser, "Company@123");
            await userManager.AddToRoleAsync(companyUser, "Company");
        }

        // Create company profile
        var company = new Company
        {
            UserId = companyUser.Id,
            CompanyName = "Tech Corp Nepal",
            Address = "Kathmandu, Nepal",
            Website = "https://techcorp.com.np",
            Industry = "Information Technology",
            IsVerified = true
        };
        context.Companies.Add(company);
        await context.SaveChangesAsync();

        // Add sample jobs
        var jobs = new List<Job>
        {
            new Job
            {
                CompanyId = company.CompanyId,
                Title = "Senior Software Engineer",
                Description = "We are looking for an experienced software engineer with expertise in .NET Core, C#, and SQL Server. You will be responsible for developing and maintaining enterprise applications.",
                Location = "Kathmandu",
                SalaryRange = "Rs. 80,000 - Rs. 120,000",
                JobType = "Full-time",
                Requirements = "3+ years experience in .NET, C#, SQL",
                Benefits = "Health insurance, Bonus, Remote work options",
                ExperienceRequired = "3+ years",
                PostedDate = DateTime.Now,
                Deadline = DateTime.Now.AddDays(30),
                IsActive = true
            },
            new Job
            {
                CompanyId = company.CompanyId,
                Title = "Frontend Developer",
                Description = "Looking for a skilled frontend developer with React experience. You will work on modern web applications.",
                Location = "Lalitpur",
                SalaryRange = "Rs. 60,000 - Rs. 90,000",
                JobType = "Full-time",
                Requirements = "React, HTML, CSS, JavaScript",
                Benefits = "Health insurance, Training opportunities",
                ExperienceRequired = "2+ years",
                PostedDate = DateTime.Now,
                Deadline = DateTime.Now.AddDays(20),
                IsActive = true
            },
            new Job
            {
                CompanyId = company.CompanyId,
                Title = "UI/UX Designer",
                Description = "Join our creative team as a UI/UX designer. You will design beautiful and intuitive interfaces.",
                Location = "Pokhara",
                SalaryRange = "Rs. 50,000 - Rs. 80,000",
                JobType = "Full-time",
                Requirements = "Figma, Adobe XD, User Research",
                Benefits = "Flexible hours, Creative environment",
                ExperienceRequired = "2+ years",
                PostedDate = DateTime.Now,
                Deadline = DateTime.Now.AddDays(25),
                IsActive = true
            }
        };
        context.Jobs.AddRange(jobs);
        await context.SaveChangesAsync();
    }

    // Create additional sample job seeker for testing
    var seekerEmail = "seeker@elevateworkforce.com";
    var seekerUser = await userManager.FindByEmailAsync(seekerEmail);
    if (seekerUser == null)
    {
        seekerUser = new User
        {
            UserName = seekerEmail,
            Email = seekerEmail,
            FullName = "John Doe",
            Phone = "9800000000",
            CreatedAt = DateTime.Now,
            IsActive = true
        };
        await userManager.CreateAsync(seekerUser, "Seeker@123");
        await userManager.AddToRoleAsync(seekerUser, "JobSeeker");

        // Create job seeker profile
        var jobSeeker = new JobSeeker
        {
            UserId = seekerUser.Id,
            Skills = "C#, ASP.NET, SQL",
            YearsExperience = 3,
            Education = "Bachelor in Computer Science",
            Location = "Kathmandu"
        };
        context.JobSeekers.Add(jobSeeker);
        await context.SaveChangesAsync();
    }
}
// ========== END SEED ==========

app.Run();