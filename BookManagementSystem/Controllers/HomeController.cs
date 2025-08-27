using System.Diagnostics;
using BookManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementSystem.Controllers
{
    public class HomeController : BaseController
    {
        public IActionResult About()
        {
            return View();
        }

        public IActionResult Support()
        {
            return View();
        }

        public IActionResult Terms()
        {
            return View();
        }
    }
}
