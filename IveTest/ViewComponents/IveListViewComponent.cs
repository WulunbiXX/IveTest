using IveTest.Dto;
using IveTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace IveTest.ViewComponents
{
    public class IveListViewComponent : ViewComponent
    {
        private readonly IveContext _context;

        public IveListViewComponent(IveContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var result = from a in _context.Basic_Ives
                         join b in _context.IdolIDs on a.IdolId equals b.Id
                         join c in _context.Employees on a.UpdateEmployeeId equals c.EmployeeId
                         select new IveDto
                         {
                             Basic_IveID = a.Basic_IveID,
                             IdolName = a.IdolName,
                             Contents = a.Contents,
                             Birth = a.Birth,
                             IdolGroup = b.Name,
                             UpdateTime = a.UpdateTime,
                             UpdateEmployeeName = c.EmployeeName,
                             Click = a.Click,
                             Enable = a.Enable,
                         };
            return View(result);
        }
    }
}
