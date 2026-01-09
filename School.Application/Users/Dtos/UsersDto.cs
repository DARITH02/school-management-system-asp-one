using System.ComponentModel.DataAnnotations;

namespace School.Application.Users.Dtos;

public class UserDto
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = "User";
    public string Provider { get; set; } = "Local";
    public bool IsEmailVerified { get; set; }

    // OTP fields
    public string? OtpCode { get; set; }
    public DateTime? OtpExpiresAt { get; set; }

}

public class CreateUserDto
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Role { get; set; } = "User";
    
    public string? Provider { get; set; } = "Local";  // optional, default Local
    public string? ProviderId { get; set; }           // optional, for Google login

}

public class UpdateUserDto
{
    public string? Username { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
    public string? Role { get; set; }
    
    
    public string? Provider { get; set; }
    public string? ProviderId { get; set; }
    public bool? IsEmailVerified { get; set; }

    
}
public class LoginUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}
public class GoogleLoginDto
{
    [Required]
    public string IdToken { get; set; } = null!;
}
public class VerifyOtpDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "OTP must be 6 digits")]
    public string Otp { get; set; } = null!;
}
