using System.ComponentModel.DataAnnotations;
namespace FutureAcademyDashboard.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email required")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password required")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Full name required")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Username required")]
    public string Username { get; set; }

    [Required(ErrorMessage = "Email required")]
    [EmailAddress]
    public string Email { get; set; }

    [Required(ErrorMessage = "Password required")]
    [MinLength(6, ErrorMessage = "Password kam se kam 6 characters ka hona chahiye")]
    [DataType(DataType.Password)]
    public string Password { get; set; }

    [Required(ErrorMessage = "Confirm password required")]
    [Compare("Password", ErrorMessage = "Passwords match nahi karte")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Role select karo")]
    public string Role { get; set; }

    public string? Phone { get; set; }
}