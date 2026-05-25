using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutureAcademyDashboard.Models
{
    public class Assignment
    {
        [Key]
        public int Id { get; set; }

        public int CourseId { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public string? PdfPath { get; set; }

        public DateTime Deadline { get; set; }

        public int TotalMarks { get; set; } = 100;

        public bool IsActive { get; set; } = true;

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [ForeignKey("CourseId")]
        public Course Course { get; set; }

        public ICollection<AssignmentSubmission> Submissions { get; set; }
    }
}
