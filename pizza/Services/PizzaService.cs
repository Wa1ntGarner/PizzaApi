using Microsoft.EntityFrameworkCore;
using PizzaApi.Data;
using PizzaApi.DTOs;
using PizzaApi.Models;

namespace PizzaApi.Services;

/// <summary>
/// Операции над меню пиццерии.
/// </summary>
public interface IPizzaService
{
    Task<PagedResult<PizzaDto>> GetPizzasAsync(
        string? search = null,
        bool onlyAvailable = true,
        bool? isVegetarian = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<PizzaDto?> GetPizzaAsync(int id, CancellationToken cancellationToken = default);

    Task<PizzaDto> CreatePizzaAsync(CreatePizzaRequest request, CancellationToken cancellationToken = default);

    Task<PizzaDto?> UpdatePizzaAsync(int id, UpdatePizzaRequest request, CancellationToken cancellationToken = default);

    Task<bool> DeletePizzaAsync(int id, CancellationToken cancellationToken = default);

    Task<bool> SetAvailabilityAsync(int id, bool isAvailable, CancellationToken cancellationToken = default);
}

/// <summary>
/// Логика работы с меню: чтение с фильтрами и пагинацией,
/// добавление, изменение, удаление и управление доступностью пиццы.
/// </summary>
public class PizzaService : IPizzaService
{
    /// <summary>Минимальная допустимая цена пиццы.</summary>
    public const decimal MinPrice = 1m;

    /// <summary>Минимальный допустимый диаметр пиццы в сантиметрах.</summary>
    public const int MinDiameterCm = 20;

    /// <summary>Максимальный допустимый диаметр пиццы в сантиметрах.</summary>
    public const int MaxDiameterCm = 45;

    private const int MaxNameLength = 80;
    private const int MaxPageSize = 100;

    private readonly AppDbContext _db;

    public PizzaService(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    public async Task<PagedResult<PizzaDto>> GetPizzasAsync(
        string? search = null,
        bool onlyAvailable = true,
        bool? isVegetarian = null,
        decimal? minPrice = null,
        decimal? maxPrice = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = _db.Pizzas.AsNoTracking();

        if (onlyAvailable)
        {
            query = query.Where(pizza => pizza.IsAvailable);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(pizza =>
                pizza.Name.Contains(term) ||
                (pizza.Description != null && pizza.Description.Contains(term)));
        }

        if (isVegetarian.HasValue)
        {
            query = query.Where(pizza => pizza.IsVegetarian == isVegetarian.Value);
        }

        if (minPrice.HasValue)
        {
            query = query.Where(pizza => pizza.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            query = query.Where(pizza => pizza.Price <= maxPrice.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pizzas = await query
            .OrderBy(pizza => pizza.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<PizzaDto>
        {
            Items = pizzas.Select(ToDto).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<PizzaDto?> GetPizzaAsync(int id, CancellationToken cancellationToken = default)
    {
        var pizza = await _db.Pizzas
            .AsNoTracking()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return pizza is null ? null : ToDto(pizza);
    }

    public async Task<PizzaDto> CreatePizzaAsync(CreatePizzaRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var name = request.Name?.Trim() ?? string.Empty;
        ValidateFields(name, request.Price, request.DiameterCm);

        var nameTaken = await _db.Pizzas.AnyAsync(pizza => pizza.Name == name, cancellationToken);
        if (nameTaken)
        {
            throw new ArgumentException($"Пицца с названием «{name}» уже есть в меню.", nameof(request));
        }

        var newPizza = new Pizza
        {
            Name = name,
            Description = request.Description?.Trim() ?? string.Empty,
            Price = request.Price,
            DiameterCm = request.DiameterCm,
            IsVegetarian = request.IsVegetarian,
            ImageUrl = request.ImageUrl,
            WeightGrams = request.WeightGrams,
            IsSpicy = request.IsSpicy,
            IsAvailable = true,
            CreatedAt = DateTime.UtcNow
        };

        _db.Pizzas.Add(newPizza);
        await _db.SaveChangesAsync(cancellationToken);

        return ToDto(newPizza);
    }

    public async Task<PizzaDto?> UpdatePizzaAsync(int id, UpdatePizzaRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var pizza = await _db.Pizzas.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (pizza is null)
        {
            return null;
        }

        var name = request.Name?.Trim() ?? string.Empty;
        ValidateFields(name, request.Price, request.DiameterCm);

        var nameTaken = await _db.Pizzas.AnyAsync(item => item.Name == name && item.Id != id, cancellationToken);
        if (nameTaken)
        {
            throw new ArgumentException($"Пицца с названием «{name}» уже есть в меню.", nameof(request));
        }

        pizza.Name = name;
        pizza.Description = request.Description?.Trim() ?? string.Empty;
        pizza.Price = request.Price;
        pizza.DiameterCm = request.DiameterCm;
        pizza.IsVegetarian = request.IsVegetarian;
        pizza.IsAvailable = request.IsAvailable;
        pizza.ImageUrl = request.ImageUrl;
        pizza.WeightGrams = request.WeightGrams;
        pizza.IsSpicy = request.IsSpicy;

        await _db.SaveChangesAsync(cancellationToken);

        return ToDto(pizza);
    }

    public async Task<bool> DeletePizzaAsync(int id, CancellationToken cancellationToken = default)
    {
        var pizza = await _db.Pizzas.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (pizza is null)
        {
            return false;
        }

        var hasOrders = await _db.OrderItems.AnyAsync(item => item.PizzaId == id, cancellationToken);
        if (hasOrders)
        {
            throw new InvalidOperationException("Нельзя удалить пиццу, которая уже используется в заказах.");
        }

        _db.Pizzas.Remove(pizza);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> SetAvailabilityAsync(int id, bool isAvailable, CancellationToken cancellationToken = default)
    {
        var pizza = await _db.Pizzas.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (pizza is null)
        {
            return false;
        }

        pizza.IsAvailable = isAvailable;
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static void ValidateFields(string name, decimal price, int diameterCm)
    {
        if (name.Length == 0)
        {
            throw new ArgumentException("Название пиццы обязательно.");
        }

        if (name.Length > MaxNameLength)
        {
            throw new ArgumentException($"Название пиццы не должно превышать {MaxNameLength} символов.");
        }

        if (price < MinPrice)
        {
            throw new ArgumentException("Цена пиццы должна быть больше нуля.");
        }

        if (diameterCm < MinDiameterCm || diameterCm > MaxDiameterCm)
        {
            throw new ArgumentException($"Диаметр пиццы должен быть от {MinDiameterCm} до {MaxDiameterCm} см.");
        }
    }

    private static PizzaDto ToDto(Pizza pizza) => new()
    {
        Id = pizza.Id,
        Name = pizza.Name,
        Description = pizza.Description,
        Price = pizza.Price,
        DiameterCm = pizza.DiameterCm,
        IsVegetarian = pizza.IsVegetarian,
        IsAvailable = pizza.IsAvailable,
        ImageUrl = pizza.ImageUrl,
        WeightGrams = pizza.WeightGrams,
        IsSpicy = pizza.IsSpicy
    };
}
