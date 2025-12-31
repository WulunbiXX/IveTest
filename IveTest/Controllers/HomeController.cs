using IveTest.Dto;
using IveTest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace IveTest.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly ClothContext _clothContext; //先在全域宣告資料庫物件

        private readonly ILogger<HomeController> _logger;

        public HomeController(ClothContext kcgContext, ILogger<HomeController> logger)
        {
            _clothContext = kcgContext;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var result = from a in _clothContext.ClothMenus
                         select new ClothsDto
                         {
                             Id = a.Id,
                             Name = a.Name,
                             brand = a.brand,
                             rate = a.rate,
                             dollers = a.dollers,
                             UpdateTime = a.UpdateTime,
                             UpdateEmployeeId = a.UpdateEmployeeId,
                             Click = a.Click,
                         };

            return View(await result.ToListAsync());
        }

        public IActionResult Details(Guid id)
        {
            var product = _clothContext.ClothMenus.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        //public IActionResult Index()
        //{
        //    var cloths = _kcgContext.
        //    return View(cloths);

        //}

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
