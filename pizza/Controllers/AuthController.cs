using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PizzaApi.DTOs;

namespace PizzaApi.Controllers;

/// <summary>
/// Регистрация, вход и выход пользователей (ASP.NET Core Identity, cookie-аутентификация).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public AuthController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
    }

    /// <summary>
    /// Регистрирует нового пользователя и сразу выполняет вход.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AuthUserDto>> Register(RegisterRequest request, CancellationToken cancellationToken)
    {
        var user = new IdentityUser { UserName = request.Email, Email = request.Email };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(error => error.Description).ToArray();
            return BadRequest(new { message = "Не удалось зарегистрировать пользователя.", errors });
        }

        await _userManager.AddToRoleAsync(user, "Client");
        await _signInManager.SignInAsync(user, isPersistent: false);

        var roles = await _userManager.GetRolesAsync(user);
        return Ok(new AuthUserDto
        {
            Email = user.Email ?? string.Empty,
            IsAuthenticated = true,
            Roles = roles.ToList()
        });
    }

    /// <summary>
    /// Выполняет вход по email и паролю.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthUserDto>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _signInManager.PasswordSignInAsync(
            request.Email,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            return Unauthorized(new { message = "Неверный email или пароль." });
        }

        var user = await _userManager.FindByEmailAsync(request.Email);
        var userRoles = user is null
            ? new List<string>()
            : (await _userManager.GetRolesAsync(user)).ToList();

        return Ok(new AuthUserDto
        {
            Email = user?.Email ?? request.Email,
            IsAuthenticated = true,
            Roles = userRoles
        });
    }

    /// <summary>
    /// Завершает сеанс текущего пользователя.
    /// </summary>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return NoContent();
    }

    /// <summary>
    /// Возвращает информацию о текущем пользователе (если вошёл).
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(AuthUserDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Me()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var user = await _userManager.GetUserAsync(User);
            var roles = user is null
                ? new List<string>()
                : (await _userManager.GetRolesAsync(user)).ToList();

            return Ok(new AuthUserDto
            {
                Email = User.Identity.Name ?? string.Empty,
                IsAuthenticated = true,
                Roles = roles
            });
        }

        return Ok(new AuthUserDto { IsAuthenticated = false });
    }
}
