namespace PizzaApi.Models;

/// <summary>
/// Акция пиццерии: баннер на главной странице и в разделе «Акции».
/// </summary>
public class Promotion
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    /// <summary>Короткая метка на баннере: «Выгодно», «Новинка», «Хит».</summary>
    public string? Badge { get; set; }

    public int DiscountPercent { get; set; }

    public string? ImageUrl { get; set; }

    /// <summary>Порядок вывода: меньше — выше.</summary>
    public int SortOrder { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime? EndsAt { get; set; }
}
