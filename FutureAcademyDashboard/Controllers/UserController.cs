using FutureAcademy.Data;
using FutureAcademyDashboard.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FutureAcademy.Controllers
{
    [Authorize(Roles = "SuperAdmin,Admin")]
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public UserController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // ── LIST ──────────────────────────────────
        public IActionResult Index(string role = "All")
        {
            ViewBag.Title = "User Management";
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
            ViewBag.SelectedRole = role;

            var query = _context.Users.AsQueryable();
            if (role != "All")
                query = query.Where(u => u.Role == role);

            // SuperAdmin sabko dekh sakta hai, Admin sirf Teacher/Student dekhe
            if (!User.IsInRole("SuperAdmin"))
                query = query.Where(u => u.Role == "Teacher" || u.Role == "Student");

            var users = query.OrderByDescending(u => u.CreatedDate).ToList();
            return View(users);
        }

        // ── CREATE ────────────────────────────────
        public IActionResult Create()
        {
            ViewBag.Title = "Add User";
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterViewModel model, IFormFile? profileImage)
        {
            if (_context.Users.Any(u => u.Email == model.Email))
                ModelState.AddModelError("Email", "Email already exists!");

            if (_context.Users.Any(u => u.Username == model.Username))
                ModelState.AddModelError("Username", "Username already taken!");

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Add User";
                ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
                return View(model);
            }

            string? imagePath = null;
            if (profileImage != null && profileImage.Length > 0)
            {
                var folder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(profileImage.FileName)}";
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await profileImage.CopyToAsync(stream);
                imagePath = $"/uploads/profiles/{fileName}";
            }

            var user = new User
            {
                FullName = model.FullName,
                Username = model.Username,
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Role = model.Role,
                Phone = model.Phone,
                ProfileImage = imagePath,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Notification
            _context.Notifications.Add(new Notification
            {
                UserId = user.Id,
                Title = "Welcome to Future Academy!",
                Message = $"Aapka account successfully ban gaya hai. Role: {user.Role}",
                Type = "success",
                CreatedDate = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{user.FullName} ka account ban gaya!";
            return RedirectToAction("Index");
        }

        // ── EDIT ──────────────────────────────────
        public IActionResult Edit(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            ViewBag.Title = "Edit User";
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
            ViewBag.ExistingImage = user.ProfileImage;

            var model = new EditUserViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Phone = user.Phone,
                IsActive = user.IsActive
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model, IFormFile? profileImage)
        {
            var user = _context.Users.Find(model.Id);
            if (user == null) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.Title = "Edit User";
                ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
                ViewBag.ExistingImage = user.ProfileImage;
                return View(model);
            }

            user.FullName = model.FullName;
            user.Username = model.Username;
            user.Email = model.Email;
            user.Role = model.Role;
            user.Phone = model.Phone;
            user.IsActive = model.IsActive;

            if (!string.IsNullOrEmpty(model.NewPassword))
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);

            if (profileImage != null && profileImage.Length > 0)
            {
                var folder = Path.Combine(_environment.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid()}{Path.GetExtension(profileImage.FileName)}";
                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await profileImage.CopyToAsync(stream);
                user.ProfileImage = $"/uploads/profiles/{fileName}";
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "User update ho gaya!";
            return RedirectToAction("Index");
        }

        // ── TOGGLE ACTIVE ─────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActive(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = user.IsActive
                ? $"{user.FullName} activate ho gaya!"
                : $"{user.FullName} deactivate ho gaya!";

            return RedirectToAction("Index");
        }

        // ── DELETE ────────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            if (!string.IsNullOrEmpty(user.ProfileImage))
            {
                var path = Path.Combine(_environment.WebRootPath,
                    user.ProfileImage.TrimStart('/'));
                if (System.IO.File.Exists(path))
                    System.IO.File.Delete(path);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "User delete ho gaya!";
            return RedirectToAction("Index");
        }

        // ── DETAIL ────────────────────────────────
        public IActionResult Detail(int id)
        {
            var user = _context.Users
                .Include(u => u.Enrollments)
                    .ThenInclude(e => e.Course)
                .FirstOrDefault(u => u.Id == id);

            if (user == null) return NotFound();

            ViewBag.Title = user.FullName;
            ViewBag.RoleLabel = User.IsInRole("SuperAdmin") ? "Super Admin" : "Admin";
            return View(user);
        }
    }
}