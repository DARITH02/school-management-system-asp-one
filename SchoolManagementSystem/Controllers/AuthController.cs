using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using School.Application.Users.Dtos;
using School.Application.Users.Interfaces;
using System.Security.Claims;

namespace SchoolManagementSystem.Controllers
{
    public class AuthController : Controller
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        // ---------------- LOGIN PAGE ----------------
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // ---------------- LOGIN POST ----------------
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginUserDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await _userService.AuthenticateAsync(dto.Email, dto.Password);
            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password");
                return View(dto);
            }
            // ✅ Check if email is verified
            if (!user.IsEmailVerified)
            {
                TempData["Error"] = "Please verify your email before logging in.";
                return RedirectToAction("VerifyOtp", new { email = user.Email });
            }

            await SignInUser(user);
            return RedirectToAction("Index", "Home");
        }

        // ---------------- LOGOUT ----------------
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // ---------------- REGISTER PAGE ----------------
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            ViewData["GoogleClientId"] = _userService.GetGoogleClientId();
            return View();
        }

        // ---------------- REGISTER POST ----------------
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(CreateUserDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            try
            {
                // 1️⃣ Create the user
                var user = await _userService.CreateAsync(dto);

                // 2️⃣ Generate OTP for email verification
                await _userService.GenerateOtpAsync(user.Email);

                // 3️⃣ Redirect to OTP verification page with email pre-filled
                return RedirectToAction("VerifyOtp", new { email = user.Email });
            }
            catch (InvalidCastException ex)
            {
                ModelState.AddModelError("Email", ex.Message);
                return View(dto);
            }
            catch (Exception)
            {
                ModelState.AddModelError("","Something went wrong");
                return View(dto);
            }
        }

        // ---------------- GOOGLE LOGIN ----------------
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleLoginDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.IdToken))
                return BadRequest("Invalid token");

            try
            {
                // Authenticate via Google
                var user = await _userService.AuthenticateWithGoogleAsync(dto.IdToken);

                // Sign in user
                await SignInUser(user);

                return Ok(new { message = "Google login successful" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Google login failed: " + ex.Message });
            }
        }

        // ---------------- HELPER: SIGN IN USER ----------------
        private async Task SignInUser(UserDto user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTime.UtcNow.AddHours(8)
                });
        }
        
        
        
 // ---------------- GET OTP PAGE ----------------
[HttpGet]
[AllowAnonymous]
public IActionResult VerifyOtp(string email)
{
    // Pass the email to the view
    ViewBag.Email = email;
    
    var dto = new VerifyOtpDto();
    if (!string.IsNullOrEmpty(email))
    {
        dto.Email = email;
    }
    
    return View(dto);
}
// ---------------- POST OTP VERIFICATION ----------------
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(VerifyOtpDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var success = await _userService.VerifyOtpAsync(dto.Email, dto.Otp);
            if (success)
            {
                TempData["Success"] = "Email verified successfully!";
                var user = await _userService.GetByEmailAsync(dto.Email);
                await SignInUser(user!); // Sign in after OTP
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError("", "Invalid OTP or it has expired.");
            return View(dto);
        }

// ---------------- RESEND OTP ----------------
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendOtp(string email)
        {
            try
            {
                var otp = await _userService.GenerateOtpAsync(email);
                TempData["Success"] = $"A new OTP has been sent to {email}";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("VerifyOtp", new { Email = email });
        }
    }
}
