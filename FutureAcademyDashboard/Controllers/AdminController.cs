using FutureAcademy.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutureAcademy.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;
        public AdminController(AppDbContext context) { _context = context; }

        public IActionResult Index()
        {
            ViewBag.Title = "Admin Dashboard";
            ViewBag.RoleLabel = "Admin";
            ViewBag.TotalStudents = _context.Users.Count(u => u.Role == "Student");
            ViewBag.TotalTeachers = _context.Users.Count(u => u.Role == "Teacher");
            ViewBag.TotalCourses = _context.Courses.Count();
            ViewBag.TotalEnrollments = _context.Enrollments.Count(e => e.IsActive);
            return View();
        }
    }
}