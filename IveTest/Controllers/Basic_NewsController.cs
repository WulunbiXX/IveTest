using IveTest.Dto;
using IveTest.Models;
using IveTest.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IveTest.Controllers
{
    public class Basic_NewsController : Controller
    {
        private readonly ClothContext _clothContext; //先在全域宣告資料庫物件

        private readonly IveContext _context;

        private readonly IFileProvider _fileProvider;


        public Basic_NewsController(ClothContext kcgContext, IFileProvider fileProvider, IveContext context)
        {
            _clothContext = kcgContext;
            _fileProvider = fileProvider;
            _context = context;
        }

        // GET: Basic_News
        public async Task<IActionResult> Index()
        {
            var result = from a in _clothContext.ClothMenus
                         join c in _context.Employees on a.UpdateEmployeeId equals c.EmployeeId
                         select new NewsDto
                         {
                             Id = a.Id,
                             Name = a.Name,
                             brand = a.brand,
                             rate = a.rate,
                             dollers = a.dollers,
                             UpdateTime = a.UpdateTime,
                             UpdateEmployeeName = c.EmployeeName,
                             Click = a.Click
                         };
            return View(await _clothContext.ClothMenus.ToListAsync());
        }

        // GET: Basic_News/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var basic_cloth = await _clothContext.ClothMenus
                .FirstOrDefaultAsync(m => m.Id == id);

            if (basic_cloth == null)
            {
                return NotFound();
            }

            return View(basic_cloth);
        }

        // GET: Basic_News/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Basic_News/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NewsCreateDto basic_cloth)
        {
            if (ModelState.IsValid)
            {
                ClothMenu insert = new ClothMenu()
                {
                    Name = basic_cloth.Name,
                    brand = basic_cloth.Brand,
                    dollers = basic_cloth.dollers,
                    rate = basic_cloth.rate,
                    UpdateTime = basic_cloth.UpdateTime,
                    Click = 0,
                    UpdateEmployeeId = 1
                };

                _clothContext.ClothMenus.Add(insert);

                await _clothContext.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            return View(basic_cloth);
        }

        // GET: Basic_News/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var Cloth_news = await (from a in _clothContext.ClothMenus
                                  where a.Id == id
                                  select new NewsEditDto
                                  {
                                      ID = a.Id,
                                      Name = a.Name,
                                      Brand = a.brand,
                                      rate = a.rate,
                                      dollers = a.dollers,
                                      UpdateTime= a.UpdateTime,                              
                                  }).SingleOrDefaultAsync();

            if (Cloth_news == null)
            {
                return NotFound();
            }

            return View(Cloth_news);
        }

        // POST: Basic_News/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, NewsEditDto Cloth_news)
        {
            if (id != Cloth_news.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var update = _clothContext.ClothMenus.Find(id);

                if (update != null)
                {
                    update.Name = Cloth_news.Name;
                    update.brand = Cloth_news.Brand;
                    update.dollers = Cloth_news.dollers;
                    update.UpdateTime = Cloth_news.UpdateTime;
                    update.rate = Cloth_news.rate;

                    //var folderPath = Path.Combine(@"d:\kcgload", "news2");
                    var folderPath = _fileProvider.GetFileInfo("news2").PhysicalPath;               
                    var filePath = Path.Combine(folderPath, update.Id + ".jpg");

                    if (!Directory.Exists(folderPath))
                    {
                        Directory.CreateDirectory(folderPath);
                    }

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await Cloth_news.File.CopyToAsync(stream);
                    }
             
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
            }
            return View(Cloth_news);
        }

        // GET: Basic_News/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var basic_cloth = await _clothContext.ClothMenus
                .FirstOrDefaultAsync(m => m.Id == id);
            if (basic_cloth == null)
            {
                return NotFound();
            }

            return View(basic_cloth);
        }

        // POST: Basic_News/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var basic_Cloth = await _clothContext.ClothMenus.FindAsync(id);
            if (basic_Cloth != null)
            {
                _clothContext.ClothMenus.Remove(basic_Cloth);
            }

            await _clothContext.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Basic_ClothExists(Guid id)
        {
            return _clothContext.ClothMenus.Any(e => e.Id == id);
        }
    }
}
