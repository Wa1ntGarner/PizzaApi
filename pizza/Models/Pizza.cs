namespace PizzaApi.Models;

/// <summary>
/// Основная сущность предметной области: пицца из меню пиццерии.
/// </summary>
public class Pizza
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int DiameterCm { get; set; }

    public bool IsVegetarian { get; set; }

    public bool IsAvailable { get; set; } = true;

    /// <summary>Путь к изображению пиццы (например, /images/margarita.svg).</summary>
    public string? ImageUrl { get; set; }

    /// <summary>Вес пиццы в граммах — показывается в карточке меню.</summary>
    public int WeightGrams { get; set; }

    /// <summary>Острая ли пицца.</summary>
    public bool IsSpicy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
