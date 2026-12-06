namespace PizzaApi.Models;

/// <summary>
/// Настройки сайта: контакты и часы работы пиццерии.
/// Хранится одна запись с идентификатором 1.
/// </summary>
public class SiteSettings
{
    public int Id { get; set; } = 1;

    public string Phone { get; set; } = string.Empty;

    public string WorkingHours { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    /// <summary>Условия доставки, выводятся в подвале сайта.</summary>
    public string DeliveryInfo { get; set; } = string.Empty;

    public string Instagram { get; set; } = string.Empty;
}
