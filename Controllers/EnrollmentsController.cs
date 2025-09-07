using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly ApplicationDbContext _db;
        public EnrollmentsController(ApplicationDbContext db) => _db = db;

        public async Task<IActionResult> Index()
        {
            var list = await _db.Enrollments
                .Include(e => e.Student).Include(e => e.Course)
                .OrderBy(e => e.Student.Name)
                .ToListAsync();
            return View(list);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.StudentId = new SelectList(await _db.Students.OrderBy(s=>s.Name).ToListAsync(), "Id", "Name");
            ViewBag.CourseId  = new SelectList(await _db.Courses.OrderBy(c=>c.Title).ToListAsync(), "Id", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int StudentId, int CourseId)
        {
            if (!await _db.Enrollments.AnyAsync(e => e.StudentId == StudentId && e.CourseId == CourseId))
            {
                _db.Enrollments.Add(new Enrollment { StudentId = StudentId, CourseId = CourseId });
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", "This enrollment already exists.");
            return await Create();
        }

        public async Task<IActionResult> Delete(int studentId, int courseId)
        {
            var e = await _db.Enrollments
                .Include(x => x.Student).Include(x => x.Course)
                .FirstOrDefaultAsync(x => x.StudentId == studentId && x.CourseId == courseId);
            if (e == null) return NotFound();
            return View(e);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int studentId, int courseId)
        {
            var e = await _db.Enrollments.FindAsync(studentId, courseId);
            if (e != null)
            {
                _db.Enrollments.Remove(e);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
