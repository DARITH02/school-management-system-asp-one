using System.ComponentModel.DataAnnotations;
using School.Domain.Common;

namespace School.Domain.Entities;

public class User:BaseEntity
{
    [Required, StringLength(100)]
    public string Username { get; set; }
    [Required, StringLength(50)]
    public string Email { get; set; }
    [Required]
    public string Password { get; set; }

    public string Role { get; set; } = "User";
    
    // ===== Google Auth =====
    [StringLength(20)]
    public string Provider { get; set; } = "Local"; // Local | Google

    [StringLength(100)]
    public string? ProviderId { get; set; }

    // ===== Email Verification / OTP =====
    public bool IsEmailVerified { get; set; } = false;

    [StringLength(6)]
    public string? EmailOtp { get; set; }

    public DateTime? OtpExpiry { get; set; }
    
    
}