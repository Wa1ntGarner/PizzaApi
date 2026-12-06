using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaApi.Data;
using PizzaApi.DTOs;
using PizzaApi.Models;
using PizzaApi.Services;

namespace PizzaApi.Controllers;

/// <summary>
/// Меню пиццерии. Чтение доступно всем, изменение — только аутентифицированным пользователям.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PizzasController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPizzaService _pizzaService;
    private readonly ILogger<PizzasController> _logger;

    public PizzasController(AppDbContext db, IPizzaService pizzaService, ILogger<PizzasController> logger)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
        _pizzaService = pizzaService ?? throw new ArgumentNullException(nameof(pizzaService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Возвращает меню с поиском, фильтрами и пагинацией.
    /// По умолчанию только доступные для заказа пиццы.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<PizzaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<PizzaDto>>> GetMenu(
        [FromQuery] string? search = null,
        [FromQuery] bool onlyAvailable = true,
        [FromQuery] bool? isVegetarian = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _pizzaService.GetPizzasAsync(
            search,
            onlyAvailable,
            isVegetarian,
            minPrice,
            maxPrice,
            page,
            pageSize,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Возвращает одну пиццу по идентификатору.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PizzaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PizzaDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var pizza = await _pizzaService.GetPizzaAsync(id, cancellationToken);
        if (pizza is null)
        {
            return NotFound(new { message = $"Пицца с идентификатором {id} не найдена." });
        }

        return Ok(pizza);
    }

    /// <summary>
    /// Добавляет новую пиццу в меню. Требует аутентификации.
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(PizzaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PizzaDto>> Create(
        [FromBody] CreatePizzaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var pizza = await _pizzaService.CreatePizzaAsync(request, cancellationToken);
            _logger.LogInformation("В меню добавлена пицца {PizzaName} (Id={PizzaId}).", pizza.Name, pizza.Id);

            return CreatedAtAction(nameof(GetById), new { id = pizza.Id }, pizza);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>
    /// Изменяет существующую пиццу. Требует аутентификации.
    /// </summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(PizzaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PizzaDto>> Update(
        int id,
        [FromBody] UpdatePizzaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var pizza = await _pizzaService.UpdatePizzaAsync(id, request, cancellationToken);
            if (pizza is null)
            {
                return NotFound(new { message = $"Пицца с идентификатором {id} не найдена." });
            }

            _logger.LogInformation("Пицца {PizzaName} (Id={PizzaId}) обновлена.", pizza.Name, pizza.Id);
            return Ok(pizza);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>
    /// Удаляет пиццу из меню. Требует аутентификации.
    /// </summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _pizzaService.DeletePizzaAsync(id, cancellationToken);
            if (!deleted)
            {
                return NotFound(new { message = $"Пицца с идентификатором {id} не найдена." });
            }

            return NoContent();
        }
        catch (InvalidOperationException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    /// <summary>
    /// Включает или выключает пиццу в меню. Требует аутентификации.
    /// </summary>
    [HttpPatch("{id:int}/availability")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetAvailability(
        int id,
        [FromQuery] bool isAvailable,
        CancellationToken cancellationToken)
    {
        var updated = await _pizzaService.SetAvailabilityAsync(id, isAvailable, cancellationToken);
        if (!updated)
        {
            return NotFound(new { message = $"Пицца с идентификатором {id} не найдена." });
        }

        return NoContent();
    }

    /// <summary>
    /// Популярные пиццы: считаются по количеству проданных штук за последние 30 дней.
    /// </summary>
    [HttpGet("popular")]
    [ProducesResponseType(typeof(List<PopularPizzaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PopularPizzaDto>>> GetPopular(
        [FromQuery] int count = 4,
        CancellationToken cancellationToken = default)
    {
        count = Math.Clamp(count, 1, 12);
        var since = DateTime.UtcNow.AddDays(-30);

        var stats = await _db.OrderItems
            .AsNoTracking()
            .Where(item => item.Order != null && item.Order.CreatedAt >= since)
            .GroupBy(item => item.PizzaId)
            .Select(group => new { PizzaId = group.Key, Sold = group.Sum(item => item.Quantity) })
            .OrderByDescending(item => item.Sold)
            .Take(count)
            .ToListAsync(cancellationToken);

        if (stats.Count == 0)
        {
            // Продаж ещё нет — показываем первые позиции меню, чтобы блок не пустовал.
            var fallback = await _db.Pizzas.AsNoTracking()
                .Where(pizza => pizza.IsAvailable)
                .OrderBy(pizza => pizza.Name)
                .Take(count)
                .ToListAsync(cancellationToken);

            return Ok(fallback.Select(pizza => new PopularPizzaDto
            {
                Pizza = ToPizzaDto(pizza),
                SoldCount = 0
            }).ToList());
        }

        var ids = stats.Select(item => item.PizzaId).ToList();
        var pizzas = await _db.Pizzas.AsNoTracking()
            .Where(pizza => ids.Contains(pizza.Id))
            .ToListAsync(cancellationToken);

        var result = stats
            .Select(stat => new PopularPizzaDto
            {
                Pizza = ToPizzaDto(pizzas.First(pizza => pizza.Id == stat.PizzaId)),
                SoldCount = stat.Sold
            })
            .ToList();

        return Ok(result);
    }

    /// <summary>
    /// Пицца месяца: максимальная выручка за последние 30 дней.
    /// </summary>
    [HttpGet("best-of-month")]
    [ProducesResponseType(typeof(PopularPizzaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<PopularPizzaDto>> GetBestOfMonth(CancellationToken cancellationToken = default)
    {
        var since = DateTime.UtcNow.AddDays(-30);

        var best = await _db.OrderItems
            .AsNoTracking()
            .Where(item => item.Order != null && item.Order.CreatedAt >= since)
            .GroupBy(item => item.PizzaId)
            .Select(group => new
            {
                PizzaId = group.Key,
                Sold = group.Sum(item => item.Quantity),
                Revenue = group.Sum(item => item.UnitPrice * item.Quantity)
            })
            .OrderByDescending(item => item.Revenue)
            .FirstOrDefaultAsync(cancellationToken);

        if (best is null)
        {
            return NoContent();
        }

        var pizza = await _db.Pizzas.AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == best.PizzaId, cancellationToken);

        if (pizza is null)
        {
            return NoContent();
        }

        return Ok(new PopularPizzaDto { Pizza = ToPizzaDto(pizza), SoldCount = best.Sold });
    }

    private static PizzaDto ToPizzaDto(Pizza pizza) => new()
    {
        Id = pizza.Id,
        Name = pizza.Name,
        Description = pizza.Description,
        Price = pizza.Price,
        DiameterCm = pizza.DiameterCm,
        IsVegetarian = pizza.IsVegetarian,
        IsAvailable = pizza.IsAvailable,
        ImageUrl = pizza.ImageUrl
    };
}