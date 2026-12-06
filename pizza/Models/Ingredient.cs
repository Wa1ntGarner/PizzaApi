namespace PizzaApi.Models;

/// <summary>
/// Ингредиент, который посетитель может добавить в конструкторе пиццы.
/// </summary>
public class Ingredient
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    /// <summary>Надбавка к цене пиццы за этот ингредиент.</summary>
    public decimal Price { get; set; }

    /// <summary>Значок для кнопки в конструкторе.</summary>
    public string Emoji { get; set; } = "🍕";

    /// <summary>Группа ингредиентов: сыры, мясо, овощи, соусы.</summary>
    public string Category { get; set; } = "Прочее";

    public bool IsAvailable { get; set; } = true;

    public int SortOrder { get; set; }
}
