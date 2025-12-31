using IveTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace IveTest.Controllers
{
    public class ClothController : Controller
    {
        private readonly ClothContext _context;

        public ClothController(ClothContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
