using Microsoft.EntityFrameworkCore;
using PizzaApi.Data;
using PizzaApi.DTOs;
using PizzaApi.Models;

namespace PizzaApi.Services;

/// <summary>
/// Операции над заказами пиццерии.
/// </summary>
public interface IOrderService
{
    Task<PagedResult<OrderDto>> GetOrdersAsync(
        string? status = null,
        string? customer = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    Task<OrderDto?> GetOrderAsync(int id, CancellationToken cancellationToken = default);

    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);

    Task<OrderDto?> UpdateOrderStatusAsync(int id, OrderStatus newStatus, CancellationToken cancellationToken = default);

    Task<bool> DeleteOrderAsync(int id, CancellationToken cancellationToken = default);
}

/// <summary>
/// Бизнес-правила оформления заказов: проверка позиций,
/// фиксация цены, расчёт стоимости доставки и смена статусов.
/// </summary>
public class OrderService : IOrderService
{
    /// <summary>Стоимость доставки, если сумма заказа меньше порога бесплатной доставки.</summary>
    public const decimal DeliveryFee = 149m;

    /// <summary>Сумма заказа, начиная с которой доставка бесплатна.</summary>
    public const decimal FreeDeliveryThreshold = 1000m;

    /// <summary>Максимальное количество одной пиццы в позиции заказа.</summary>
    public const int MaxQuantityPerItem = 20;

    private const int MaxCustomerNameLength = 100;
    private const int MaxPhoneLength = 20;
    private const int MaxAddressLength = 200;
    private const int MaxPageSize = 100;

    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db ?? throw new ArgumentNullException(nameof(db));
    }

    /// <summary>
    /// Стоимость доставки зависит от суммы позиций заказа.
    /// </summary>
    public static decimal CalculateDeliveryFee(decimal subtotal)
        => subtotal >= FreeDeliveryThreshold ? 0m : DeliveryFee;

    public async Task<PagedResult<OrderDto>> GetOrdersAsync(
        string? status = null,
        string? customer = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, MaxPageSize);

        var query = QueryWithItems();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var parsedStatus))
        {
            query = query.Where(order => order.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(customer))
        {
            var term = customer.Trim();
            query = query.Where(order => order.CustomerName.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var orders = await query
            .OrderByDescending(order => order.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<OrderDto>
        {
            Items = orders.Select(ToDto).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<OrderDto?> GetOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await QueryWithItems()
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return order is null ? null : ToDto(order);
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Items is null || request.Items.Count == 0)
        {
            throw new ArgumentException("Заказ должен содержать хотя бы одну позицию.", nameof(request));
        }

        var customerName = request.CustomerName?.Trim() ?? string.Empty;
        var customerPhone = request.CustomerPhone?.Trim() ?? string.Empty;
        var address = request.Address?.Trim() ?? string.Empty;

        if (customerName.Length == 0 || customerName.Length > MaxCustomerNameLength)
        {
            throw new ArgumentException(
                $"Имя клиента обязательно и не должно превышать {MaxCustomerNameLength} символов.",
                nameof(request));
        }

        if (customerPhone.Length == 0 || customerPhone.Length > MaxPhoneLength)
        {
            throw new ArgumentException(
                $"Телефон клиента обязателен и не должен превышать {MaxPhoneLength} символов.",
                nameof(request));
        }

        if (address.Length == 0 || address.Length > MaxAddressLength)
        {
            throw new ArgumentException(
                $"Адрес доставки обязателен и не должен превышать {MaxAddressLength} символов.",
                nameof(request));
        }

        var order = new Order
        {
            CustomerName = customerName,
            CustomerPhone = customerPhone,
            Address = address,
            Status = OrderStatus.New,
            CreatedAt = DateTime.UtcNow
        };

        foreach (var requestedItem in request.Items)
        {
            if (requestedItem.Quantity < 1 || requestedItem.Quantity > MaxQuantityPerItem)
            {
                throw new ArgumentException(
                    $"Количество одной пиццы должно быть от 1 до {MaxQuantityPerItem}.",
                    nameof(request));
            }

            var pizza = await _db.Pizzas
                .AsNoTracking()
                .FirstOrDefaultAsync(item => item.Id == requestedItem.PizzaId, cancellationToken);

            if (pizza is null)
            {
                throw new InvalidOperationException($"Пицца с идентификатором {requestedItem.PizzaId} не найдена.");
            }

            if (!pizza.IsAvailable)
            {
                throw new InvalidOperationException($"Пицца «{pizza.Name}» недоступна для заказа.");
            }

            var unitPrice = pizza.Price;
            string? customName = null;
            string? ingredientsSummary = null;

            if (requestedItem.IngredientIds is { Count: > 0 })
            {
                var ingredientIds = requestedItem.IngredientIds.Distinct().ToList();
                var ingredients = await _db.Ingredients
                    .AsNoTracking()
                    .Where(item => ingredientIds.Contains(item.Id))
                    .ToListAsync(cancellationToken);

                if (ingredients.Count != ingredientIds.Count)
                {
                    throw new InvalidOperationException("Некоторые ингредиенты не найдены.");
                }

                if (ingredients.Any(item => !item.IsAvailable))
                {
                    throw new InvalidOperationException("Один из выбранных ингредиентов недоступен.");
                }

                unitPrice += ingredients.Sum(item => item.Price);
                ingredientsSummary = string.Join(", ", ingredients
                    .OrderBy(item => item.SortOrder)
                    .Select(item => item.Name));

                customName = string.IsNullOrWhiteSpace(requestedItem.CustomName)
                    ? $"Своя пицца на основе «{pizza.Name}»"
                    : requestedItem.CustomName.Trim();
            }

            order.Items.Add(new OrderItem
            {
                PizzaId = pizza.Id,
                Quantity = requestedItem.Quantity,
                UnitPrice = unitPrice,
                CustomName = customName,
                IngredientsSummary = ingredientsSummary
            });
        }

        var subtotal = order.Items.Sum(item => item.UnitPrice * item.Quantity);
        order.TotalPrice = subtotal + CalculateDeliveryFee(subtotal);

        _db.Orders.Add(order);
        await _db.SaveChangesAsync(cancellationToken);

        return await GetOrderAsync(order.Id, cancellationToken) ?? ToDto(order);
    }

    public async Task<OrderDto?> UpdateOrderStatusAsync(int id, OrderStatus newStatus, CancellationToken cancellationToken = default)
    {
        var order = await _db.Orders
            .Include(item => item.Items)
            .ThenInclude(item => item.Pizza)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        if (order is null)
        {
            return null;
        }

        if (!IsValidTransition(order.Status, newStatus))
        {
            throw new InvalidOperationException(
                $"Недопустимый переход статуса заказа: из «{order.Status}» в «{newStatus}».");
        }

        order.Status = newStatus;
        await _db.SaveChangesAsync(cancellationToken);

        return ToDto(order);
    }

    public async Task<bool> DeleteOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        var order = await _db.Orders.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (order is null)
        {
            return false;
        }

        _db.Orders.Remove(order);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    /// <summary>
    /// Допустимые переходы статусов заказа.
    /// </summary>
    private static bool IsValidTransition(OrderStatus current, OrderStatus next)
    {
        if (current == next)
        {
            return true;
        }

        return current switch
        {
            OrderStatus.New => next is OrderStatus.Cooking or OrderStatus.Cancelled,
            OrderStatus.Cooking => next is OrderStatus.Delivering or OrderStatus.Cancelled,
            OrderStatus.Delivering => next is OrderStatus.Completed,
            _ => false
        };
    }

    private IQueryable<Order> QueryWithItems() => _db.Orders
        .AsNoTracking()
        .Include(order => order.Items)
        .ThenInclude(item => item.Pizza);

    private static OrderDto ToDto(Order order) => new()
    {
        Id = order.Id,
        CustomerName = order.CustomerName,
        CustomerPhone = order.CustomerPhone,
        Address = order.Address,
        Status = order.Status.ToString(),
        TotalPrice = order.TotalPrice,
        CreatedAt = order.CreatedAt,
        Items = order.Items
            .Select(item => new OrderItemDto
            {
                PizzaId = item.PizzaId,
                PizzaName = item.Pizza?.Name ?? string.Empty,
                CustomName = item.CustomName,
                IngredientsSummary = item.IngredientsSummary,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                LineTotal = item.UnitPrice * item.Quantity
            })
            .ToList()
    };
}
