using System.Security.Claims;
using EduHub.Api.Data;
using EduHub.Api.Dtos;
using EduHub.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<ApplicationUser> users, ITokenService tokens) : ControllerBase
{
    /// <summary>Đăng ký tài khoản mới với vai trò Member.</summary>
    [HttpPost("register")]
    [ProducesResponseType<UserDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await users.FindByEmailAsync(email) is not null)
            return Problem(title: "Conflict", detail: $"Email '{email}' đã được đăng ký.", statusCode: StatusCodes.Status409Conflict);

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim()
        };

        var result = await users.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            foreach (var err in result.Errors)
                ModelState.AddModelError("Password", err.Description);
            return ValidationProblem(ModelState);
        }

        await users.AddToRoleAsync(user, IdentitySeeder.MemberRole);
        var roles = await users.GetRolesAsync(user);
        var dto = new UserDto(user.Id, user.Email!, user.FirstName, user.LastName, roles.ToList());
        return Created("/api/auth/me", dto);
    }

    /// <summary>Đăng nhập bằng email và mật khẩu để nhận JWT access token.</summary>
    [HttpPost("login")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await users.FindByEmailAsync(email);

        // Luôn trả cùng một thông báo 401 để tránh lộ thông tin tài khoản tồn tại
        if (user is null || !await users.CheckPasswordAsync(user, request.Password))
            return Problem(title: "Unauthorized", detail: "Email hoặc mật khẩu không đúng.", statusCode: StatusCodes.Status401Unauthorized);

        var token = await tokens.CreateAccessTokenAsync(user);
        return Ok(new TokenResponse(token.Token, token.ExpiresAt));
    }

    /// <summary>Trả về thông tin người dùng trích xuất từ JWT hiện tại.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<MeDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public IActionResult Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var email = User.FindFirstValue(ClaimTypes.Email);
        var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var isAdmin = User.IsInRole(IdentitySeeder.AdminRole);
        return Ok(new MeDto(userId, email, roles, isAdmin));
    }
}
