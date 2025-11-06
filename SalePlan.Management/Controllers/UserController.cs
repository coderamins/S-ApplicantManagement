using ApplicantManagement.Repository;
using SalePlan.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;

namespace SalePlan.Management.Controllers
{
    public class UserController : Controller
    {
        private readonly UserRepository _userRepo;
        public UserController()
        {
            _userRepo = new UserRepository();
        }
        // GET: User
        public ActionResult Login()
        {
            return View();
        }

        //[HttpPost]
        //public async Task<IActionResult> Register(RegisterViewModel model)
        //{
        //    // اعتبارسنجی داده‌ها
        //    if (!ModelState.IsValid)
        //    {
        //        return View(model);
        //    }

        //    // هش کردن رمز عبور
        //    var passwordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

        //    var user = new User
        //    {
        //        Username = model.Username,
        //        PasswordHash = passwordHash,
        //        Email = model.Email
        //    };

        //    _context.Users.Add(user);
        //    await _context.SaveChangesAsync();

        //    // ... سایر عملیات پس از ثبت‌نام

        //    return RedirectToAction("Login");
        //}

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = _userRepo.FindUser(model.UserName);
            if (user == null)
            {
                ModelState.AddModelError(string.Empty, "کاربری با این نام کاربری یافت نشد.");
                return View(model);
            }

            // مقایسه رمز عبور وارد شده با رمز عبور هش شده در دیتابیس
            if (!BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "رمز عبور وارد شده صحیح نیست.");
                return View(model);
            }

            // ایجاد یک کوکی یا توکن برای احراز هویت کاربر در درخواست‌های بعدی
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            // سایر ادعاها (Claims) مانند نقش کاربر، ایمیل و ...
        };

            var claimsIdentity = new ClaimsIdentity(claims, "ApplicationCookie");
            //HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            var ctx = Request.GetOwinContext();
            var authManager = ctx.Authentication;
            authManager.SignIn(claimsIdentity);

            return RedirectToAction("Index", "Home");

        }


        public ActionResult LogOut(LoginViewModel model)
        {
            var ctx = Request.GetOwinContext();
            var authManager = ctx.Authentication;
            authManager.SignOut();

            return RedirectToAction("Login", "User");

        }
    }
}