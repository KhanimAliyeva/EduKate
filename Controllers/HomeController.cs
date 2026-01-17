using System.Diagnostics;
using EduKate.Models;
using Microsoft.AspNetCore.Mvc;

namespace EduKate.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
