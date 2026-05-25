using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace FutureAcademyDashboard.Models
{
    public class User
    {
      
            [Key]
            public int Id { get; set; }

            [Required]
            [StringLength(100)]
            public string FullName { get; set; }

            [Required]
            [StringLength(50)]
            public string Username { get; set; }

            [Required]
            [StringLength(100)]
            public string Email { get; set; }

            [Required]
            public string PasswordHash { get; set; }

            [Required]
            public string Role { get; set; } // SuperAdmin, Admin, Teacher, Student

            [StringLength(15)]
            public string? Phone { get; set; }

            public string? ProfileImage { get; set; }

            public bool IsActive { get; set; } = true;

            public DateTime CreatedDate { get; set; } = DateTime.Now;

            public DateTime? LastLogin { get; set; }

            // Navigation
            public ICollection<Enrollment> Enrollments { get; set; }
            public ICollection<Notification> Notifications { get; set; }
    }
    
}
