using Microsoft.AspNetCore.Mvc;

namespace HMS_Full.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
