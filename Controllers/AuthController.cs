using Microsoft.AspNetCore.Mvc;
using HMS_Full.Data;
using HMS_Full.Models;
using System.Linq;

namespace HMS_Full.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _context;
        public AuthController(AppDbContext context) { _context = context; }

        public IActionResult Login() => View();
        public IActionResult PatientLogin() => View();
        public IActionResult DoctorLogin() => View();
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            var user = _context.Users.FirstOrDefault(x => x.Username == username && x.Password == password);
            if (user != null) return RedirectToAction("Dashboard", "Admin");
            ViewBag.Error = "Invalid";
            return View();
        }

        [HttpPost]
        public IActionResult Register(User u)
        {
            _context.Users.Add(u);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
    }
}
