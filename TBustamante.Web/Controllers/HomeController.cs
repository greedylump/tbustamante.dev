using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TBustamante.Web.Models;

namespace TBustamante.Web.Controllers
{
    public class HomeController : Controller
    {
        [HttpGet("/")]
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet("/about")]
        public IActionResult About()
        {
            return View();
        }

        [HttpGet("/work")]
        public IActionResult Work()
        {
            return View();
        }

        [HttpGet("/projects")]
        public IActionResult Projects()
        {
            return View();
        }

        [HttpGet("/resume")]
        public IActionResult Resume()
        {
            return View();
        }

        [HttpGet("/contact")]
        public IActionResult Contact()
        {
            return View();
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
