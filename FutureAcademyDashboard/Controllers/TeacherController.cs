using FutureAcademy.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FutureAcademy.Controllers
{
    [Authorize(Roles = "Teacher")]
    public class TeacherController : Controller
    {
        private readonly AppDbContext _context;
        public TeacherController(AppDbContext context) { _context = context; }

        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            ViewBag.Title = "Teacher Dashboard";
            ViewBag.RoleLabel = "Teacher";
            ViewBag.MyCourses = _context.Courses.Count(c => c.TeacherId == userId);
            ViewBag.TotalStudents = _context.Enrollments
                .Where(e => e.Course.TeacherId == userId && e.IsActive)
                .Select(e => e.UserId).Distinct().Count();
            return View();
        }
    }
}