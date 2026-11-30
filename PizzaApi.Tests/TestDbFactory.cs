using Microsoft.EntityFrameworkCore;
using PizzaApi.Data;

namespace PizzaApi.Tests;

/// <summary>
/// Создаёт AppDbContext на провайдере EF Core InMemory,
/// чтобы тесты не зависели от реального SQL Server.
/// </summary>
internal static class TestDbFactory
{
    public static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"pizza-tests-{Guid.NewGuid():N}")
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        // Изоляция тестов: удаляем стартовые (seed) данные,
        // чтобы каждый тест работал с пустой базой.
        context.OrderItems.RemoveRange(context.OrderItems);
        context.Orders.RemoveRange(context.Orders);
        context.Pizzas.RemoveRange(context.Pizzas);
        context.SaveChanges();

        return context;
    }
}
