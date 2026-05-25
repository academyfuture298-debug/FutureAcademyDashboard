using FutureAcademy.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FutureAcademy.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class SuperAdminController : Controller
    {
        private readonly AppDbContext _context;
        public SuperAdminController(AppDbContext context) { _context = context; }

        public IActionResult Index()
        {
            ViewBag.Title = "Super Admin Dashboard";
            ViewBag.RoleLabel = "Super Admin";
            ViewBag.TotalUsers = _context.Users.Count();
            ViewBag.TotalStudents = _context.Users.Count(u => u.Role == "Student");
            ViewBag.TotalTeachers = _context.Users.Count(u => u.Role == "Teacher");
            ViewBag.TotalCourses = _context.Courses.Count();
            return View();
        }
    }
}