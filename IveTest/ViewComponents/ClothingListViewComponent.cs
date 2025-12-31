using IveTest.Controllers;
using IveTest.Dto;
using IveTest.Models;
using Microsoft.AspNetCore.Mvc;

namespace IveTest.ViewComponents
{
    public class ClothingListViewComponent: ViewComponent
    {
        private readonly ClothContext _clothContext; //先在全域宣告資料庫物件

        public ClothingListViewComponent(ClothContext kcgContext)
        {
            _clothContext = kcgContext;
        }

        public IViewComponentResult Invoke()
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

            return View(result);
        }

    }
}
