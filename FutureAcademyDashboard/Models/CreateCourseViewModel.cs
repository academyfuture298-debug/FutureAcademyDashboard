using System.ComponentModel.DataAnnotations;

namespace FutureAcademyDashboard.Models
{
    public class CreateCourseViewModel
    {
        [Required(ErrorMessage = "Course name required")]
        public string CourseName { get; set; }

        [Required(ErrorMessage = "Course code required")]
        public string CourseCode { get; set; }

        public string? Description { get; set; }

        public int? TeacherId { get; set; }

        public int Credits { get; set; } = 3;

        public decimal MonthlyFee { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public IFormFile? ImageFile { get; set; }
    }

    public class EditCourseViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course name required")]
        public string CourseName { get; set; }

        [Required(ErrorMessage = "Course code required")]
        public string CourseCode { get; set; }

        public string? Description { get; set; }

        public int? TeacherId { get; set; }

        public int Credits { get; set; } = 3;

        public decimal MonthlyFee { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        public string? ExistingImage { get; set; }

        public IFormFile? ImageFile { get; set; }
    }
}
