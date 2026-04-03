using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using ElevateWorkForceJobPortal.Models;

namespace ElevateWorkForceJobPortal.Controllers
{
    public class TestController : Controller
    {
        private readonly UserManager<User> _userManager;

        public TestController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string email, string password, string fullname)
        {
            var user = new User
            {
                UserName = email,
                Email = email,
                FullName = fullname
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                ViewBag.Message = "User created successfully!";
            }
            else
            {
                ViewBag.Error = string.Join(", ", result.Errors.Select(e => e.Description));
            }

            return View();
        }
    }
}