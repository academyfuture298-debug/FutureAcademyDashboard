using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutureAcademyDashboard.Models
{
    public class AssignmentSubmission
    {
        [Key]
        public int Id { get; set; }

        public int AssignmentId { get; set; }
        public int UserId { get; set; }

        public string? SubmissionPdfPath { get; set; }

        [StringLength(500)]
        public string? StudentNote { get; set; }

        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        public int? ObtainedMarks { get; set; }

        [StringLength(500)]
        public string? Feedback { get; set; }

        public bool IsGraded { get; set; } = false;

        [ForeignKey("AssignmentId")]
        public Assignment Assignment { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }
    }
}
