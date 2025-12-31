using Microsoft.AspNetCore.Mvc;

namespace IveTest.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
