using BaiTap4.Models;
using Microsoft.AspNetCore.Mvc;

namespace BaiTap4.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Đăng ký thành công!";
            }
            else
            {
                ViewBag.Message = "Đăng ký thất bại!";
            }

            return View(user);
        }
    }
}