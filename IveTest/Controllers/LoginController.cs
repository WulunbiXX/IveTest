using IveTest.Dto;
using IveTest.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace IveTest.Controllers
{
    //匿名也可到登入頁面
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly IveContext _context;
        private readonly ClothContext _clothContext;

        public LoginController(IveContext context, ClothContext clothContext)
        {
            _context = context;
            _clothContext = clothContext;
        }

        public IActionResult Index()
        {
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return View();
            //** 到登入頁面時會做登出
        }

        [HttpPost]
        public IActionResult Index(LoginDto value)
        {
            var employee = _context.Employees.
                FirstOrDefault(e => e.Account.ToLower() == value.Account.ToLower()
                && e.Password == value.Password);

            if (employee != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, value.Account),
                    new Claim("FullName", employee.EmployeeName),
                    new Claim("EmployeeId", employee.EmployeeId.ToString())
                };

                var roles = _clothContext.Roles
                    .Where(r => r.EmployeeId == employee.EmployeeId)
                    .Select(r => r.Name);

                foreach (var role in roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }


                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Message = "帳號或密碼錯誤";
                return View(value);
            }
        }

        // 自動登入 Guest
        public IActionResult GuestLogin() { 
            var claims = new List<Claim> 
            { 
                new Claim(ClaimTypes.Name, "Guest"), 
                new Claim("FullName", "訪客"), 
                new Claim("EmployeeId", "0"), 
                new Claim(ClaimTypes.Role, "User") // 手動建立了使用者的身分(寫死)
            };


            //ClaimsIdentity 存放使用者的資訊
            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme); 
            HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            //CookieAuthentication 之後讀取cookie資訊,框架就認為使用者已經登入

            return RedirectToAction("Index", "Home"); 
        }

    }
}
