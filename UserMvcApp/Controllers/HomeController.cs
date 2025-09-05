using Microsoft.AspNetCore.Mvc;

namespace UserMvcApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Users");
        }
    }
}
