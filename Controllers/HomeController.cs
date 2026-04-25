using System.Diagnostics;
using Homework2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Homework2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        [Route("/product")]
        public IActionResult Product()
        {
            if (ModelState.IsValid)
            {
                return View("~/Views/Home/Product.cshtml");
            }
            else
            {
                return BadRequest("Page Can not found");
            }
        }

        [HttpGet]
        [Route("/GetProduct")]
        public IActionResult getProduct([FromQuery] Product pro)
        {
            if (ModelState.IsValid)
            {
                return Json(pro);
            }
            return BadRequest("Not found request ");
        }
    }
}
