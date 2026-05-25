using FutureAcademy.Data;
using FutureAcademyDashboard.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FutureAcademy.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class CourseController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CourseController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ── LIST ──────────────────────────────────
        public IActionResult Index()
        {
            ViewBag.Title = "Course Management";
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";

            var courses = _context.Courses
                .Include(c => c.Teacher)
                .Include(c => c.Enrollments)
                .OrderByDescending(c => c.CreatedDate)
                .ToList();

            return View(courses);
        }

        // ── CREATE ────────────────────────────────
        public IActionResult Create()
        {
            ViewBag.Title = "Add Course";
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
            ViewBag.Teachers = _context.Users
                .Where(u => u.Role == "Teacher" && u.IsActive)
                .ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCourseViewModel model)
        {
            if (_context.Courses.Any(c => c.CourseCode == model.CourseCode))
                ModelState.AddModelError("CourseCode", "Course code already exists!");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Add Course";
                ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
                ViewBag.Teachers = _context.Users
                    .Where(u => u.Role == "Teacher" && u.IsActive).ToList();
                return View(model);
            }

            string? imagePath = null;
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var folder = Path.Combine(_environment.WebRootPath, "uploads", "courses");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ImageFile.FileName)}";
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await model.ImageFile.CopyToAsync(stream);
                imagePath = $"/uploads/courses/{fileName}";
            }

            var course = new Course
            {
                CourseName = model.CourseName,
                CourseCode = model.CourseCode,
                Description = model.Description,
                TeacherId = model.TeacherId,
                Credits = model.Credits,
                MonthlyFee = model.MonthlyFee,
                CourseImage = imagePath ?? "/images/course-default.jpg",
                IsActive = model.IsActive,
                CreatedDate = DateTime.Now
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            // Students ko notification
            var studentIds = await _context.Users
                .Where(u => u.Role == "Student" && u.IsActive)
                .Select(u => u.Id).ToListAsync();

            foreach (var sid in studentIds)
            {
                _context.Notifications.Add(new Notification
                {
                    UserId = sid,
                    Title = "New Course Available!",
                    Message = $"'{model.CourseName}' ({model.CourseCode}) course add hua hai. Enroll karo!",
                    Type = "success",
                    Link = "/Student/AvailableCourses",
                    CreatedDate = DateTime.Now
                });
            }
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{model.CourseName}' course ban gaya!";
            return RedirectToAction("Index");
        }

        // ── EDIT ──────────────────────────────────
        public IActionResult Edit(int id)
        {
            var course = _context.Courses.Find(id);
            if (course == null) return NotFound();

            ViewBag.Title = "Edit Course";
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
            ViewBag.Teachers = _context.Users
                .Where(u => u.Role == "Teacher" && u.IsActive).ToList();

            var model = new EditCourseViewModel
            {
                Id = course.Id,
                CourseName = course.CourseName,
                CourseCode = course.CourseCode,
                Description = course.Description,
                TeacherId = course.TeacherId,
                Credits = course.Credits,
                MonthlyFee = course.MonthlyFee,
                IsActive = course.IsActive,
                ExistingImage = course.CourseImage
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditCourseViewModel model)
        {
            var course = _context.Courses.Find(model.Id);
            if (course == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Edit Course";
                ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
                ViewBag.Teachers = _context.Users
                    .Where(u => u.Role == "Teacher" && u.IsActive).ToList();
                return View(model);
            }

            course.CourseName = model.CourseName;
            course.CourseCode = model.CourseCode;
            course.Description = model.Description;
            course.TeacherId = model.TeacherId;
            course.Credits = model.Credits;
            course.MonthlyFee = model.MonthlyFee;
            course.IsActive = model.IsActive;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                var folder = Path.Combine(_environment.WebRootPath, "uploads", "courses");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ImageFile.FileName)}";
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await model.ImageFile.CopyToAsync(stream);
                course.CourseImage = $"/uploads/courses/{fileName}";
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Course update ho gaya!";
            return RedirectToAction("Index");
        }

        // ── DELETE ────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var course = _context.Courses
                .Include(c => c.Enrollments)
                .FirstOrDefault(c => c.Id == id);

            if (course == null) return NotFound();

            _context.Enrollments.RemoveRange(course.Enrollments);
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Course delete ho gaya!";
            return RedirectToAction("Index");
        }

        // ── ENROLLED STUDENTS ─────────────────────
        public IActionResult EnrolledStudents(int id)
        {
            var course = _context.Courses
                .Include(c => c.Enrollments)
                    .ThenInclude(e => e.User)
                .FirstOrDefault(c => c.Id == id);

            if (course == null) return NotFound();

            ViewBag.Title = $"{course.CourseName} — Students";
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
            ViewBag.CourseName = course.CourseName;

            var students = course.Enrollments
                .Where(e => e.IsActive)
                .Select(e => e.User)
                .ToList();

            return View(students);
        }
    }
}