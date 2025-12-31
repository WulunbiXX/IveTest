using IveTest.Dto;
using IveTest.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace IveTest.Controllers
{
    public class NewsController : Controller
    {
        private readonly IveContext _context;

        public NewsController(IveContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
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

            return View(await result.ToListAsync());
        }
    }
}
