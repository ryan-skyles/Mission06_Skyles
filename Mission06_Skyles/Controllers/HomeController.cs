using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission06_Skyles.Models;
using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;
//using Mission06_Skyles.Models;

namespace Mission06_Skyles.Controllers
{
    public class HomeController : Controller
    {
        private MovieEntryContext _context;

        public HomeController(MovieEntryContext temp)
        {
            _context = temp;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult AboutJoel()
        {
            return View();
        }

        [HttpGet]
        public IActionResult MovieEntry()
        {
            return View();
        }

        [HttpPost]
        public IActionResult MovieEntry(MovieEntry response)
        {
            _context.MovieEntries.Add(response); //Add record to the database
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
    }
}
