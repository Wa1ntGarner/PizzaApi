using System.ComponentModel.DataAnnotations;

namespace PizzaApi.DTOs;

/// <summary>
/// Данные для регистрации нового пользователя.
/// </summary>
public class RegisterRequest
{
    [Required(ErrorMessage = "Email обязателен.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль обязателен.")]
    [MinLength(6, ErrorMessage = "Пароль должен содержать не менее 6 символов.")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Данные для входа пользователя.
/// </summary>
public class LoginRequest
{
    [Required(ErrorMessage = "Email обязателен.")]
    [EmailAddress(ErrorMessage = "Некорректный формат email.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Пароль обязателен.")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// Информация о текущем пользователе, возвращаемая клиенту.
/// </summary>
public class AuthUserDto
{
    public string Email { get; set; } = string.Empty;

    public bool IsAuthenticated { get; set; }

    /// <summary>
    /// Роли пользователя: Admin — управление меню и заказами, Client — оформление заказов.
    /// </summary>
    public List<string> Roles { get; set; } = new();
}
