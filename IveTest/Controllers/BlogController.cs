using IveTest.Dto;
using IveTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace IveTest.Controllers
{
    public class BlogController : Controller
    {
        private readonly ClothContext _clothContext; //先在全域宣告資料庫物件

        public BlogController(ClothContext kcgContext)
        {
            _clothContext = kcgContext;
        }

        public async Task<IActionResult> Index()
        {
            var result = await _clothContext.BlogMenus
                .Select(a => new BlogDto { 
                    Id = a.Id, 
                    ContextTitle = a.ContextTitle, 
                    ContextDetail = a.ContextDetail, 
                    CreateDate = a.CreateDate, 
                    Click = a.Click, 
                }).ToListAsync(); 

            return View(result);
        }

        public async Task<IActionResult> Index2()
        {
            var result = await _clothContext.BlogMenus
                .Select(a => new BlogDto
                {
                    Id = a.Id,
                    ContextTitle = a.ContextTitle,
                    ContextDetail = a.ContextDetail,
                    CreateDate = a.CreateDate,
                    Click = a.Click,
                })
                .Skip(5)        //跳過前五筆
                .ToListAsync();

            return View(result);
        }
    }
}
