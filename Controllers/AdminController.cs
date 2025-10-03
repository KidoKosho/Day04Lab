using Microsoft.AspNetCore.Mvc;

namespace Day04Lab.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Dashboard()
        {
            ViewData["Title"] = "Dashboard";
            return View();
        }
        public IActionResult Users()
        {
            ViewData["Title"] = "Quản lý người dùng";
            return View();
        }
    }
}
