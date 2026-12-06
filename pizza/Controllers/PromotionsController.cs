using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaApi.Data;
using PizzaApi.DTOs;
using PizzaApi.Models;

namespace PizzaApi.Controllers;

/// <summary>
/// Акции пиццерии. Активные акции видны всем, управление — администратору.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PromotionsController : ControllerBase
{
    private readonly AppDbContext _db;

    public PromotionsController(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    /// <summary>Список акций. onlyActive=true возвращает только действующие акции.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<PromotionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PromotionDto>>> GetAll(
        [FromQuery] bool onlyActive = true,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var query = _db.Promotions.AsNoTracking();

        if (onlyActive)
        {
            query = query.Where(item => item.IsActive && (item.EndsAt == null || item.EndsAt > now));
        }

        var items = await query
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .Select(item => new PromotionDto
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                Badge = item.Badge,
                DiscountPercent = item.DiscountPercent,
                ImageUrl = item.ImageUrl,
                SortOrder = item.SortOrder,
                IsActive = item.IsActive,
                EndsAt = item.EndsAt
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    /// <summary>Создание акции.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(PromotionDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<PromotionDto>> Create(
        PromotionRequest request,
        CancellationToken cancellationToken)
    {
        var promotion = new Promotion
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            Badge = request.Badge,
            DiscountPercent = request.DiscountPercent,
            ImageUrl = request.ImageUrl,
            SortOrder = request.SortOrder,
            IsActive = request.IsActive,
            EndsAt = request.EndsAt
        };

        _db.Promotions.Add(promotion);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAll), new { }, ToDto(promotion));
    }

    /// <summary>Изменение акции.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(PromotionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PromotionDto>> Update(
        int id,
        PromotionRequest request,
        CancellationToken cancellationToken)
    {
        var promotion = await _db.Promotions.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (promotion is null)
        {
            return NotFound(new { message = $"Акция {id} не найдена." });
        }

        promotion.Title = request.Title.Trim();
        promotion.Description = request.Description?.Trim() ?? string.Empty;
        promotion.Badge = request.Badge;
        promotion.DiscountPercent = request.DiscountPercent;
        promotion.ImageUrl = request.ImageUrl;
        promotion.SortOrder = request.SortOrder;
        promotion.IsActive = request.IsActive;
        promotion.EndsAt = request.EndsAt;

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(ToDto(promotion));
    }

    /// <summary>Удаление акции.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var promotion = await _db.Promotions.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (promotion is null)
        {
            return NotFound(new { message = $"Акция {id} не найдена." });
        }

        _db.Promotions.Remove(promotion);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private static PromotionDto ToDto(Promotion promotion) => new()
    {
        Id = promotion.Id,
        Title = promotion.Title,
        Description = promotion.Description,
        Badge = promotion.Badge,
        DiscountPercent = promotion.DiscountPercent,
        ImageUrl = promotion.ImageUrl,
        SortOrder = promotion.SortOrder,
        IsActive = promotion.IsActive,
        EndsAt = promotion.EndsAt
    };
}
