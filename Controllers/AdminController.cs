using Microsoft.AspNetCore.Mvc;

namespace HMS_Full.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard() => View();
    }
}
