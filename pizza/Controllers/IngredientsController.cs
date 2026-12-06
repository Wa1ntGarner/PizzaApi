using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PizzaApi.Data;
using PizzaApi.DTOs;
using PizzaApi.Models;

namespace PizzaApi.Controllers;

/// <summary>
/// Ингредиенты конструктора пиццы. Чтение доступно всем, изменение — администратору.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class IngredientsController : ControllerBase
{
    private readonly AppDbContext _db;

    public IngredientsController(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    /// <summary>Список ингредиентов. Параметр onlyAvailable скрывает отключённые.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<IngredientDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<IngredientDto>>> GetAll(
        [FromQuery] bool onlyAvailable = false,
        CancellationToken cancellationToken = default)
    {
        var query = _db.Ingredients.AsNoTracking();

        if (onlyAvailable)
        {
            query = query.Where(item => item.IsAvailable);
        }

        var items = await query
            .OrderBy(item => item.SortOrder)
            .ThenBy(item => item.Id)
            .Select(item => new IngredientDto
            {
                Id = item.Id,
                Name = item.Name,
                Price = item.Price,
                Emoji = item.Emoji,
                Category = item.Category,
                IsAvailable = item.IsAvailable,
                SortOrder = item.SortOrder
            })
            .ToListAsync(cancellationToken);

        return Ok(items);
    }

    /// <summary>Добавление ингредиента.</summary>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IngredientDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<IngredientDto>> Create(
        IngredientRequest request,
        CancellationToken cancellationToken)
    {
        var ingredient = new Ingredient
        {
            Name = request.Name.Trim(),
            Price = request.Price,
            Emoji = request.Emoji,
            Category = request.Category,
            IsAvailable = request.IsAvailable,
            SortOrder = request.SortOrder
        };

        _db.Ingredients.Add(ingredient);
        await _db.SaveChangesAsync(cancellationToken);

        return CreatedAtAction(nameof(GetAll), new { }, ToDto(ingredient));
    }

    /// <summary>Изменение ингредиента.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(IngredientDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IngredientDto>> Update(
        int id,
        IngredientRequest request,
        CancellationToken cancellationToken)
    {
        var ingredient = await _db.Ingredients.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ingredient is null)
        {
            return NotFound(new { message = $"Ингредиент {id} не найден." });
        }

        ingredient.Name = request.Name.Trim();
        ingredient.Price = request.Price;
        ingredient.Emoji = request.Emoji;
        ingredient.Category = request.Category;
        ingredient.IsAvailable = request.IsAvailable;
        ingredient.SortOrder = request.SortOrder;

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(ToDto(ingredient));
    }

    /// <summary>Удаление ингредиента.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var ingredient = await _db.Ingredients.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ingredient is null)
        {
            return NotFound(new { message = $"Ингредиент {id} не найден." });
        }

        _db.Ingredients.Remove(ingredient);
        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private static IngredientDto ToDto(Ingredient ingredient) => new()
    {
        Id = ingredient.Id,
        Name = ingredient.Name,
        Price = ingredient.Price,
        Emoji = ingredient.Emoji,
        Category = ingredient.Category,
        IsAvailable = ingredient.IsAvailable,
        SortOrder = ingredient.SortOrder
    };
}
