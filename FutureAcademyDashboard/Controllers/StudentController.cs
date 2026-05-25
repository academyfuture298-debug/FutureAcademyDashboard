using FutureAcademy.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FutureAcademy.Controllers
{
    [Authorize(Roles = "Student")]
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context) { _context = context; }

        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            ViewBag.Title = "Student Dashboard";
            ViewBag.RoleLabel = "Student";
            ViewBag.EnrolledCourses = _context.Enrollments
                .Count(e => e.UserId == userId && e.IsActive);
            return View();
        }
    }
}