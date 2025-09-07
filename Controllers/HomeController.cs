using Microsoft.AspNetCore.Mvc;
using StudentManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _db;
        public HomeController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var stats = new
            {
                Students = await _db.Students.CountAsync(),
                Courses  = await _db.Courses.CountAsync(),
                Enrollments = await _db.Enrollments.CountAsync()
            };
            ViewData["Stats"] = stats;
            return View();
        }
    }
}
