using Microsoft.EntityFrameworkCore;
using PizzaApi.DTOs;
using PizzaApi.Models;
using PizzaApi.Services;

namespace PizzaApi.Tests;

public class PizzaServiceTests
{
    [Fact]
    public async Task CreatePizzaAsync_WithZeroPrice_ThrowsArgumentException()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var request = new CreatePizzaRequest
        {
            Name = "Нулевая цена",
            Description = "Проверка валидации",
            Price = 0m,
            DiameterCm = 30
        };

        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreatePizzaAsync(request));

        Assert.Contains("Цена", exception.Message);
    }

    [Fact]
    public async Task CreatePizzaAsync_WithDiameterOutOfRange_ThrowsArgumentException()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var request = new CreatePizzaRequest
        {
            Name = "Слишком большая",
            Price = 500m,
            DiameterCm = PizzaService.MaxDiameterCm + 1
        };

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreatePizzaAsync(request));
    }

    [Fact]
    public async Task CreatePizzaAsync_WithValidRequest_AddsPizzaToMenu()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var request = new CreatePizzaRequest
        {
            Name = "  Фирменная  ",
            Description = "Секретный рецепт",
            Price = 890m,
            DiameterCm = 35,
            IsVegetarian = false
        };

        var created = await service.CreatePizzaAsync(request);

        Assert.True(created.Id > 0);
        Assert.Equal("Фирменная", created.Name);
        Assert.Equal(890m, created.Price);
        Assert.True(created.IsAvailable);
        Assert.True(await context.Pizzas.AnyAsync(pizza => pizza.Id == created.Id));
    }

    [Fact]
    public async Task CreatePizzaAsync_WithDuplicateName_ThrowsArgumentException()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var request = new CreatePizzaRequest
        {
            Name = "Дубль",
            Price = 500m,
            DiameterCm = 30
        };

        await service.CreatePizzaAsync(request);

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreatePizzaAsync(request));
    }

    [Fact]
    public async Task GetPizzasAsync_OnlyAvailable_SkipsUnavailablePizzas()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var available = await service.CreatePizzaAsync(new CreatePizzaRequest
        {
            Name = "Доступная",
            Price = 400m,
            DiameterCm = 25
        });

        var hidden = await service.CreatePizzaAsync(new CreatePizzaRequest
        {
            Name = "Скрытая",
            Price = 700m,
            DiameterCm = 40
        });

        await service.SetAvailabilityAsync(hidden.Id, false);

        var menu = await service.GetPizzasAsync(onlyAvailable: true);
        var fullMenu = await service.GetPizzasAsync(onlyAvailable: false);

        Assert.Contains(menu.Items, pizza => pizza.Id == available.Id);
        Assert.DoesNotContain(menu.Items, pizza => pizza.Id == hidden.Id);
        Assert.All(menu.Items, pizza => Assert.True(pizza.IsAvailable));
        Assert.Contains(fullMenu.Items, pizza => pizza.Id == hidden.Id);
    }

    [Fact]
    public async Task SetAvailabilityAsync_ForUnknownPizza_ReturnsFalse()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var updated = await service.SetAvailabilityAsync(id: 999_999, isAvailable: false);

        Assert.False(updated);
    }

    [Fact]
    public async Task GetPizzasAsync_WithSearch_FiltersByNameOrDescription()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        await service.CreatePizzaAsync(new CreatePizzaRequest { Name = "Маргарита", Price = 450m, DiameterCm = 30 });
        await service.CreatePizzaAsync(new CreatePizzaRequest { Name = "Пепперони", Price = 590m, DiameterCm = 30 });

        var result = await service.GetPizzasAsync(search: "Маргарит");

        Assert.Single(result.Items);
        Assert.Equal("Маргарита", result.Items.Single().Name);
    }

    [Fact]
    public async Task GetPizzasAsync_WithVegetarianFilter_ReturnsOnlyVegetarian()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        await service.CreatePizzaAsync(new CreatePizzaRequest { Name = "Вегетарианская", Price = 450m, DiameterCm = 30, IsVegetarian = true });
        await service.CreatePizzaAsync(new CreatePizzaRequest { Name = "Мясная", Price = 590m, DiameterCm = 30, IsVegetarian = false });

        var result = await service.GetPizzasAsync(isVegetarian: true);

        Assert.Single(result.Items);
        Assert.True(result.Items.Single().IsVegetarian);
    }

    [Fact]
    public async Task GetPizzasAsync_WithPagination_ReturnsRequestedPage()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        for (var i = 1; i <= 5; i++)
        {
            await service.CreatePizzaAsync(new CreatePizzaRequest { Name = $"Пицца {i}", Price = 300m + i, DiameterCm = 30 });
        }

        var page1 = await service.GetPizzasAsync(page: 1, pageSize: 2);
        var page3 = await service.GetPizzasAsync(page: 3, pageSize: 2);

        Assert.Equal(2, page1.Items.Count);
        Assert.Equal(5, page1.TotalCount);
        Assert.Equal(3, page1.TotalPages);
        Assert.Single(page3.Items);
        Assert.False(page3.HasNext);
    }

    [Fact]
    public async Task UpdatePizzaAsync_WithValidRequest_UpdatesPizza()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var created = await service.CreatePizzaAsync(new CreatePizzaRequest { Name = "Старое имя", Price = 400m, DiameterCm = 30 });

        var updated = await service.UpdatePizzaAsync(created.Id, new UpdatePizzaRequest
        {
            Name = "Новое имя",
            Description = "Обновлено",
            Price = 500m,
            DiameterCm = 35,
            IsVegetarian = true,
            IsAvailable = false
        });

        Assert.NotNull(updated);
        Assert.Equal("Новое имя", updated!.Name);
        Assert.Equal(500m, updated.Price);
        Assert.Equal(35, updated.DiameterCm);
        Assert.False(updated.IsAvailable);
    }

    [Fact]
    public async Task UpdatePizzaAsync_UnknownId_ReturnsNull()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var updated = await service.UpdatePizzaAsync(999, new UpdatePizzaRequest
        {
            Name = "X",
            Price = 100m,
            DiameterCm = 30
        });

        Assert.Null(updated);
    }

    [Fact]
    public async Task DeletePizzaAsync_UnknownId_ReturnsFalse()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        Assert.False(await service.DeletePizzaAsync(999));
    }

    [Fact]
    public async Task DeletePizzaAsync_PizzaInOrders_ThrowsInvalidOperationException()
    {
        await using var context = TestDbFactory.CreateContext();
        var service = new PizzaService(context);

        var pizza = await service.CreatePizzaAsync(new CreatePizzaRequest { Name = "Занятая", Price = 500m, DiameterCm = 30 });

        var order = new Order { CustomerName = "Анна", CustomerPhone = "+7", Address = "адрес", Status = OrderStatus.New };
        context.Orders.Add(order);
        context.OrderItems.Add(new OrderItem { Order = order, PizzaId = pizza.Id, Quantity = 1, UnitPrice = 500m });
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.DeletePizzaAsync(pizza.Id));
    }
}
