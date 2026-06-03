using Microsoft.AspNetCore.Mvc;
using Museum_Management_System.Data;
using System.Linq;

namespace Museum_Management_System.Controllers
{
    public class AuthController : Controller
    {
        private readonly MuseumContext _context;

        public AuthController(MuseumContext context)
        {
            _context = context;
        }



        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Username == username && x.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetString("Username", user.Username);
                HttpContext.Session.SetString("Role", user.Role);

                if (user.Role == "Admin")
                    return RedirectToAction("AdminDashboard", "Home");

                return RedirectToAction("UserDashboard", "Home");
            }

            ViewBag.Error = "Invalid username or password";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
