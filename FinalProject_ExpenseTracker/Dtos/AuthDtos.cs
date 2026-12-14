using System.ComponentModel.DataAnnotations;

namespace FinalProject_ExpenseTracker.Dtos;

// What a client sends to create an account.
public class RegisterDto
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be 3 to 50 characters.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be 6 to 100 characters.")]
    public string Password { get; set; } = "";
}

// What a client sends to log in.
public class LoginDto
{
    [Required(ErrorMessage = "Username is required.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Password is required.")]
    public string Password { get; set; } = "";
}

// What the API sends back after a successful login.
public class AuthResponseDto
{
    public string Token { get; set; } = "";
}