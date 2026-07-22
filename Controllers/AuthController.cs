using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using KrishIndustriesApi.Data;
using KrishIndustriesApi.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace KrishIndustriesApi.Controllers;

[ApiController, Route("api/auth")]
public class AuthController(AppDbContext db, IConfiguration config) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var u = await db.AdminUsers.SingleOrDefaultAsync(x =>
            x.Email == dto.Email.ToLower() && x.IsActive
        );
        if (u is null || !BCrypt.Net.BCrypt.Verify(dto.Password, u.PasswordHash))
            return Unauthorized(new ApiResponse(false, "Invalid credentials"));
        return Ok(
            new ApiResponse(
                true,
                "Login successful",
                new
                {
                    token = Token(u),
                    user = new
                    {
                        u.Id,
                        u.Name,
                        u.Email,
                        u.Role,
                        u.ProfileImage,
                    },
                }
            )
        );
    }

    [Authorize, HttpPost("logout")]
    public IActionResult Logout() =>
        Ok(new ApiResponse(true, "Logged out. Discard the JWT on the client."));

    [Authorize, HttpGet("profile")]
    public async Task<IActionResult> Profile() =>
        Ok(new ApiResponse(true, "Profile retrieved", await Current()));

    [Authorize, HttpPut("profile")]
    public async Task<IActionResult> Profile(ProfileDto d)
    {
        var u = await Current();
        u.Name = d.Name;
        u.Phone = d.Phone;
        u.ProfileImage = d.ProfileImage;
        u.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Profile updated", u));
    }

    [Authorize, HttpPost("change-password")]
    public async Task<IActionResult> Change(ChangePasswordDto d)
    {
        var u = await Current();
        if (!BCrypt.Net.BCrypt.Verify(d.CurrentPassword, u.PasswordHash))
            return BadRequest(new ApiResponse(false, "Current password is incorrect"));
        u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(d.NewPassword);
        u.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return Ok(new ApiResponse(true, "Password changed"));
    }

    async Task<Models.AdminUser> Current()
    {
        var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        return await db.AdminUsers.FindAsync(id) ?? throw new UnauthorizedAccessException();
    }

    string Token(Models.AdminUser u)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Secret"]!));
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, u.Id.ToString()),
            new Claim(ClaimTypes.Email, u.Email),
            new Claim(ClaimTypes.Role, u.Role),
        };
        return new JwtSecurityTokenHandler().WriteToken(
            new JwtSecurityToken(
                config["Jwt:Issuer"],
                config["Jwt:Audience"],
                claims,
                expires: DateTime.UtcNow.AddMinutes(config.GetValue<int>("Jwt:ExpiryMinutes")),
                signingCredentials: new(key, SecurityAlgorithms.HmacSha256)
            )
        );
    }
}
