using IveTest.Dto;
using IveTest.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IveTest.Controllers
{
    [Authorize(Roles = "user")]
    public class IveController : Controller
    {
        private readonly ClothContext _clothContext; //先在全域宣告資料庫物件

        public IveController(ClothContext kcgContext)
        {
            _clothContext = kcgContext;
        }


        public IActionResult Index([FromQuery] string keyword)
        {
            var query = _clothContext.ClothMenus.AsQueryable();
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(c => c.Name.Contains(keyword));
            }
            var result = query.Select(a => new ClothsDto
            {
                Id = a.Id,
                Name = a.Name,
                brand = a.brand,
                rate = a.rate,
                dollers = a.dollers,
                UpdateTime = a.UpdateTime,
                UpdateEmployeeId = a.UpdateEmployeeId,
                Click = a.Click,
            }).ToList(); return View(result);
        }

        public IActionResult Details(Guid id)
        {
            var folder = Path.Combine(@"D:\kcgupload", "news2"); 
            var allFiles = Directory.GetFiles(folder, "*.jpg"); 
            var random = new Random(); 
            var selected = allFiles.OrderBy(x => random.Next()).Take(4).ToList();

            var product = _clothContext.ClothMenus.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            // 如果你有 ClothsDto，可以轉換再傳給 View
            var dto = new ClothsDto
            {
                Id = product.Id,
                Name = product.Name,
                brand = product.brand,
                rate = product.rate,
                dollers = product.dollers,
                UpdateTime = product.UpdateTime,
                UpdateEmployeeId = product.UpdateEmployeeId,
                Click = product.Click,
                RandomImages = selected
                .Select(f => $"/kcgupload/news2/{Path.GetFileName(f)}")
                .ToList()
            };

            return View(dto);
        }

    }
}
