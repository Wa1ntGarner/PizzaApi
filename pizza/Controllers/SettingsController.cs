using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaApi.Data;
using PizzaApi.DTOs;
using PizzaApi.Models;

namespace PizzaApi.Controllers;

/// <summary>
/// Настройки сайта: телефон, часы работы, адрес и условия доставки.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private const int SingletonId = 1;

    private readonly AppDbContext _db;

    public SettingsController(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    /// <summary>Текущие настройки сайта. Если записи нет, возвращаются значения по умолчанию.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(SiteSettingsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SiteSettingsDto>> Get(CancellationToken cancellationToken)
    {
        var settings = await _db.SiteSettings.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == SingletonId, cancellationToken);

        return Ok(settings is null ? new SiteSettingsDto() : ToDto(settings));
    }

    /// <summary>Изменение настроек сайта.</summary>
    [HttpPut]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(SiteSettingsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SiteSettingsDto>> Update(
        UpdateSiteSettingsRequest request,
        CancellationToken cancellationToken)
    {
        var settings = await _db.SiteSettings.FirstOrDefaultAsync(item => item.Id == SingletonId, cancellationToken);

        if (settings is null)
        {
            settings = new SiteSettings { Id = SingletonId };
            _db.SiteSettings.Add(settings);
        }

        settings.Phone = request.Phone.Trim();
        settings.WorkingHours = request.WorkingHours.Trim();
        settings.Address = request.Address?.Trim() ?? string.Empty;
        settings.Email = request.Email?.Trim() ?? string.Empty;
        settings.DeliveryInfo = request.DeliveryInfo?.Trim() ?? string.Empty;
        settings.Instagram = request.Instagram?.Trim() ?? string.Empty;

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(ToDto(settings));
    }

    private static SiteSettingsDto ToDto(SiteSettings settings) => new()
    {
        Phone = settings.Phone,
        WorkingHours = settings.WorkingHours,
        Address = settings.Address,
        Email = settings.Email,
        DeliveryInfo = settings.DeliveryInfo,
        Instagram = settings.Instagram
    };
}
