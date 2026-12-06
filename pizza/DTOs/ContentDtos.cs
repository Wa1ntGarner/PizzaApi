using System.ComponentModel.DataAnnotations;

namespace PizzaApi.DTOs;

/// <summary>Ингредиент конструктора пиццы.</summary>
public class IngredientDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string Emoji { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public bool IsAvailable { get; set; }

    public int SortOrder { get; set; }
}

/// <summary>Данные для создания или изменения ингредиента.</summary>
public class IngredientRequest
{
    [Required(ErrorMessage = "Название ингредиента обязательно.")]
    [MaxLength(60, ErrorMessage = "Название не должно превышать 60 символов.")]
    public string Name { get; set; } = string.Empty;

    [Range(0, 10000, ErrorMessage = "Цена ингредиента должна быть от 0 до 10 000 ₽.")]
    public decimal Price { get; set; }

    [MaxLength(8, ErrorMessage = "Значок не должен превышать 8 символов.")]
    public string Emoji { get; set; } = "🍕";

    [MaxLength(40, ErrorMessage = "Категория не должна превышать 40 символов.")]
    public string Category { get; set; } = "Прочее";

    public bool IsAvailable { get; set; } = true;

    public int SortOrder { get; set; }
}

/// <summary>Акция пиццерии.</summary>
public class PromotionDto
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string? Badge { get; set; }

    public int DiscountPercent { get; set; }

    public string? ImageUrl { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; }

    public DateTime? EndsAt { get; set; }
}

/// <summary>Данные для создания или изменения акции.</summary>
public class PromotionRequest
{
    [Required(ErrorMessage = "Название акции обязательно.")]
    [MaxLength(100, ErrorMessage = "Название не должно превышать 100 символов.")]
    public string Title { get; set; } = string.Empty;

    [MaxLength(400, ErrorMessage = "Описание не должно превышать 400 символов.")]
    public string Description { get; set; } = string.Empty;

    [MaxLength(20, ErrorMessage = "Метка не должна превышать 20 символов.")]
    public string? Badge { get; set; }

    [Range(0, 90, ErrorMessage = "Скидка должна быть от 0 до 90 %.")]
    public int DiscountPercent { get; set; }

    [MaxLength(300, ErrorMessage = "Адрес изображения не должен превышать 300 символов.")]
    public string? ImageUrl { get; set; }

    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime? EndsAt { get; set; }
}

/// <summary>Настройки сайта с контактами и часами работы.</summary>
public class SiteSettingsDto
{
    public string Phone { get; set; } = string.Empty;

    public string WorkingHours { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string DeliveryInfo { get; set; } = string.Empty;

    public string Instagram { get; set; } = string.Empty;
}

/// <summary>Данные для изменения настроек сайта.</summary>
public class UpdateSiteSettingsRequest
{
    [Required(ErrorMessage = "Телефон обязателен.")]
    [MaxLength(40, ErrorMessage = "Телефон не должен превышать 40 символов.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Часы работы обязательны.")]
    [MaxLength(120, ErrorMessage = "Часы работы не должны превышать 120 символов.")]
    public string WorkingHours { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Адрес не должен превышать 200 символов.")]
    public string Address { get; set; } = string.Empty;

    [MaxLength(120, ErrorMessage = "Email не должен превышать 120 символов.")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Условия доставки не должны превышать 200 символов.")]
    public string DeliveryInfo { get; set; } = string.Empty;

    [MaxLength(120, ErrorMessage = "Ссылка на соцсеть не должна превышать 120 символов.")]
    public string Instagram { get; set; } = string.Empty;
}

/// <summary>Пицца в подборке «Популярное» с количеством проданных штук.</summary>
public class PopularPizzaDto
{
    public PizzaDto Pizza { get; set; } = new();

    public int SoldCount { get; set; }
}
