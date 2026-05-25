using System.ComponentModel.DataAnnotations;

namespace FutureAcademyDashboard.Models
{
    public class EditUserViewModel
    {
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Role { get; set; }

        public string? Phone { get; set; }

        public bool IsActive { get; set; }

        // Optional — sirf tabhi change ho jab fill karo
        [MinLength(6, ErrorMessage = "Password kam se kam 6 characters")]
        public string? NewPassword { get; set; }
    }
}
