using System.ComponentModel.DataAnnotations;

namespace PizzaApi.DTOs;

/// <summary>
/// Пицца, возвращаемая клиенту API.
/// </summary>
public class PizzaDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DiameterCm { get; set; }

    public bool IsVegetarian { get; set; }

    public bool IsAvailable { get; set; }

    public string? ImageUrl { get; set; }

    public int WeightGrams { get; set; }

    public bool IsSpicy { get; set; }
}

/// <summary>
/// Данные для добавления новой пиццы в меню.
/// </summary>
public class CreatePizzaRequest
{
    [Required(ErrorMessage = "Название пиццы обязательно.")]
    [MaxLength(80, ErrorMessage = "Название не должно превышать 80 символов.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400, ErrorMessage = "Описание не должно превышать 400 символов.")]
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DiameterCm { get; set; }

    public bool IsVegetarian { get; set; }

    [MaxLength(300, ErrorMessage = "Адрес изображения не должен превышать 300 символов.")]
    public string? ImageUrl { get; set; }

    [Range(200, 3000, ErrorMessage = "Вес пиццы должен быть от 200 до 3000 грамм.")]
    public int WeightGrams { get; set; }

    public bool IsSpicy { get; set; }
}

/// <summary>
/// Данные для изменения существующей пиццы.
/// </summary>
public class UpdatePizzaRequest
{
    [Required(ErrorMessage = "Название пиццы обязательно.")]
    [MaxLength(80, ErrorMessage = "Название не должно превышать 80 символов.")]
    public string Name { get; set; } = string.Empty;

    [MaxLength(400, ErrorMessage = "Описание не должно превышать 400 символов.")]
    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DiameterCm { get; set; }

    public bool IsVegetarian { get; set; }

    public bool IsAvailable { get; set; }

    [MaxLength(300, ErrorMessage = "Адрес изображения не должен превышать 300 символов.")]
    public string? ImageUrl { get; set; }

    [Range(200, 3000, ErrorMessage = "Вес пиццы должен быть от 200 до 3000 грамм.")]
    public int WeightGrams { get; set; }

    public bool IsSpicy { get; set; }
}
