using School.Application.Users.Dtos;
using School.Domain.Entities;

namespace School.Application.Users.Interfaces;

public interface IUserService
{
    
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto?>  GetByEmailAsync(string email);
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto>  CreateAsync(CreateUserDto dto);
    Task<UserDto?> UpdateAsync(int id , UpdateUserDto dto);
    Task<bool> DeleteAsync(int id);
    Task<UserDto>  AuthenticateAsync(string username, string password);

    Task<UserDto> AuthenticateWithGoogleAsync(string idToken);
    public string GetGoogleClientId();
    
    
    // OTP methods
    Task<string> GenerateOtpAsync(string email);
    Task<bool> VerifyOtpAsync(string email, string otp);
    
    

}