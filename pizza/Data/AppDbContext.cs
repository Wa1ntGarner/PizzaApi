using Microsoft.EntityFrameworkCore;
using PizzaApi.Models;

namespace PizzaApi.Data;

/// <summary>
/// Контекст данных предметной области пиццерии: пиццы, заказы и позиции заказов.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Pizza> Pizzas => Set<Pizza>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    public DbSet<Promotion> Promotions => Set<Promotion>();

    public DbSet<SiteSettings> SiteSettings => Set<SiteSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Pizza>(entity =>
        {
            entity.ToTable("Pizzas");
            entity.Property(pizza => pizza.Name).IsRequired().HasMaxLength(80);
            entity.Property(pizza => pizza.Description).HasMaxLength(400);
            entity.Property(pizza => pizza.ImageUrl).HasMaxLength(300);
            entity.Property(pizza => pizza.Price).HasPrecision(9, 2);
            entity.HasIndex(pizza => pizza.Name).IsUnique();
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.Property(order => order.CustomerName).IsRequired().HasMaxLength(100);
            entity.Property(order => order.CustomerPhone).IsRequired().HasMaxLength(20);
            entity.Property(order => order.Address).IsRequired().HasMaxLength(200);
            entity.Property(order => order.TotalPrice).HasPrecision(9, 2);
            entity.Property(order => order.Status).HasConversion<string>().HasMaxLength(20);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.Property(item => item.UnitPrice).HasPrecision(9, 2);
            entity.Ignore(item => item.LineTotal);
            entity.Property(item => item.CustomName).HasMaxLength(100);
            entity.Property(item => item.IngredientsSummary).HasMaxLength(300);

            entity.HasOne(item => item.Order)
                .WithMany(order => order.Items)
                .HasForeignKey(item => item.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(item => item.Pizza)
                .WithMany(pizza => pizza.OrderItems)
                .HasForeignKey(item => item.PizzaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ingredient>(entity =>
        {
            entity.ToTable("Ingredients");
            entity.Property(item => item.Name).IsRequired().HasMaxLength(60);
            entity.Property(item => item.Price).HasPrecision(9, 2);
            entity.Property(item => item.Emoji).HasMaxLength(8);
            entity.Property(item => item.Category).HasMaxLength(40);
        });

        modelBuilder.Entity<Promotion>(entity =>
        {
            entity.ToTable("Promotions");
            entity.Property(item => item.Title).IsRequired().HasMaxLength(100);
            entity.Property(item => item.Description).HasMaxLength(400);
            entity.Property(item => item.Badge).HasMaxLength(20);
            entity.Property(item => item.ImageUrl).HasMaxLength(300);
        });

        modelBuilder.Entity<SiteSettings>(entity =>
        {
            entity.ToTable("SiteSettings");
            entity.Property(item => item.Phone).HasMaxLength(40);
            entity.Property(item => item.WorkingHours).HasMaxLength(120);
            entity.Property(item => item.Address).HasMaxLength(200);
            entity.Property(item => item.Email).HasMaxLength(120);
            entity.Property(item => item.DeliveryInfo).HasMaxLength(200);
            entity.Property(item => item.Instagram).HasMaxLength(120);
        });

        SeedData(modelBuilder);
        SeedContent(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var createdAt = new DateTime(2026, 1, 15, 9, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Pizza>().HasData(
            new Pizza
            {
                Id = 1,
                Name = "Маргарита",
                Description = "Томатный соус, моцарелла, базилик",
                Price = 450m,
                DiameterCm = 30,
                IsVegetarian = true,
                IsAvailable = true,
                ImageUrl = "/images/margarita.svg",
                WeightGrams = 520,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 2,
                Name = "Пепперони",
                Description = "Томатный соус, моцарелла, острая пепперони",
                Price = 590m,
                DiameterCm = 30,
                IsVegetarian = false,
                IsAvailable = true,
                ImageUrl = "/images/pepperoni.svg",
                WeightGrams = 620,
                IsSpicy = true,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 3,
                Name = "Четыре сыра",
                Description = "Моцарелла, дорблю, чеддер, пармезан",
                Price = 620m,
                DiameterCm = 30,
                IsVegetarian = true,
                IsAvailable = true,
                ImageUrl = "/images/cheese.svg",
                WeightGrams = 680,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 4,
                Name = "Мясная",
                Description = "Ветчина, бекон, колбаса, говядина",
                Price = 720m,
                DiameterCm = 40,
                IsVegetarian = false,
                IsAvailable = true,
                ImageUrl = "/images/meat.svg",
                WeightGrams = 750,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 5,
                Name = "Гавайская",
                Description = "Курица, ананас, моцарелла, соус",
                Price = 640m,
                DiameterCm = 35,
                IsVegetarian = false,
                IsAvailable = true,
                ImageUrl = "/images/hawaiian.svg",
                WeightGrams = 640,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 6,
                Name = "Овощная",
                Description = "Перец, шампиньоны, оливки, томаты черри",
                Price = 560m,
                DiameterCm = 30,
                IsVegetarian = true,
                IsAvailable = true,
                ImageUrl = "/images/veggie.svg",
                WeightGrams = 560,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 7,
                Name = "Дьябло",
                Description = "Острый соус, халапеньо, пепперони",
                Price = 680m,
                DiameterCm = 35,
                IsVegetarian = false,
                IsAvailable = false,
                ImageUrl = "/images/diablo.svg",
                WeightGrams = 610,
                IsSpicy = true,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 8,
                Name = "Барбекю",
                Description = "Соус барбекю, курица, бекон, лук",
                Price = 690m,
                DiameterCm = 35,
                IsVegetarian = false,
                IsAvailable = true,
                ImageUrl = "/images/bbq.svg",
                WeightGrams = 700,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 9,
                Name = "Цезарь",
                Description = "Курица, салат, пармезан, соус цезарь",
                Price = 660m,
                DiameterCm = 30,
                IsVegetarian = false,
                IsAvailable = true,
                ImageUrl = "/images/cheese.svg",
                WeightGrams = 590,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 10,
                Name = "Грибная",
                Description = "Шампиньоны, моцарелла, сливочный соус",
                Price = 580m,
                DiameterCm = 30,
                IsVegetarian = true,
                IsAvailable = true,
                ImageUrl = "/images/mushroom.svg",
                WeightGrams = 550,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 11,
                Name = "Морская",
                Description = "Креветки, мидии, моцарелла, чеснок",
                Price = 850m,
                DiameterCm = 35,
                IsVegetarian = false,
                IsAvailable = true,
                ImageUrl = "/images/sea.svg",
                WeightGrams = 630,
                IsSpicy = false,

                CreatedAt = createdAt
            },
            new Pizza
            {
                Id = 12,
                Name = "Пепперони XL",
                Description = "Двойная пепперони, моцарелла",
                Price = 790m,
                DiameterCm = 40,
                IsVegetarian = false,
                IsAvailable = true,
                ImageUrl = "/images/pepperoni-xl.svg",
                WeightGrams = 900,
                IsSpicy = true,

                CreatedAt = createdAt
            });

        modelBuilder.Entity<Order>().HasData(
            new Order
            {
                Id = 1,
                CustomerName = "Иван Петров",
                CustomerPhone = "+7-900-000-00-01",
                Address = "г. Москва, ул. Пушкина, д. 10, кв. 5",
                Status = OrderStatus.Completed,
                TotalPrice = 1040m,
                CreatedAt = createdAt.AddHours(3)
            },
            new Order
            {
                Id = 2,
                CustomerName = "Мария Иванова",
                CustomerPhone = "+7-900-000-00-02",
                Address = "г. Москва, ул. Тверская, д. 1",
                Status = OrderStatus.Delivering,
                TotalPrice = 1690m,
                CreatedAt = createdAt.AddHours(4)
            },
            new Order
            {
                Id = 3,
                CustomerName = "Алексей Смирнов",
                CustomerPhone = "+7-900-000-00-03",
                Address = "г. Москва, пр-т Мира, д. 20",
                Status = OrderStatus.New,
                TotalPrice = 869m,
                CreatedAt = createdAt.AddHours(5)
            });

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem
            {
                Id = 1,
                OrderId = 1,
                PizzaId = 1,
                Quantity = 1,
                UnitPrice = 450m
            },
            new OrderItem
            {
                Id = 2,
                OrderId = 1,
                PizzaId = 2,
                Quantity = 1,
                UnitPrice = 590m
            },
            new OrderItem
            {
                Id = 3,
                OrderId = 2,
                PizzaId = 3,
                Quantity = 2,
                UnitPrice = 620m
            },
            new OrderItem
            {
                Id = 4,
                OrderId = 2,
                PizzaId = 1,
                Quantity = 1,
                UnitPrice = 450m
            },
            new OrderItem
            {
                Id = 5,
                OrderId = 3,
                PizzaId = 4,
                Quantity = 1,
                UnitPrice = 720m
            });
    }

    private static void SeedContent(ModelBuilder modelBuilder)
    {
        var ingredients = new[]
        {
            new Ingredient { Id = 1, Name = "Моцарелла", Price = 60m, Emoji = "🧀", Category = "Сыры", SortOrder = 1 },
            new Ingredient { Id = 2, Name = "Пармезан", Price = 80m, Emoji = "🧀", Category = "Сыры", SortOrder = 2 },
            new Ingredient { Id = 3, Name = "Пепперони", Price = 90m, Emoji = "🍕", Category = "Мясо", SortOrder = 3 },
            new Ingredient { Id = 4, Name = "Ветчина", Price = 70m, Emoji = "🥓", Category = "Мясо", SortOrder = 4 },
            new Ingredient { Id = 5, Name = "Бекон", Price = 80m, Emoji = "🥓", Category = "Мясо", SortOrder = 5 },
            new Ingredient { Id = 6, Name = "Курица", Price = 75m, Emoji = "🍗", Category = "Мясо", SortOrder = 6 },
            new Ingredient { Id = 7, Name = "Грибы", Price = 50m, Emoji = "🍄", Category = "Овощи", SortOrder = 7 },
            new Ingredient { Id = 8, Name = "Оливки", Price = 45m, Emoji = "🫒", Category = "Овощи", SortOrder = 8 },
            new Ingredient { Id = 9, Name = "Болгарский перец", Price = 40m, Emoji = "🫑", Category = "Овощи", SortOrder = 9 },
            new Ingredient { Id = 10, Name = "Халапеньо", Price = 45m, Emoji = "🌶", Category = "Овощи", SortOrder = 10 },
            new Ingredient { Id = 11, Name = "Ананас", Price = 55m, Emoji = "🍍", Category = "Овощи", SortOrder = 11 },
            new Ingredient { Id = 12, Name = "Томаты", Price = 35m, Emoji = "🍅", Category = "Овощи", SortOrder = 12 },
        };

        modelBuilder.Entity<Ingredient>().HasData(ingredients);

        modelBuilder.Entity<SiteSettings>().HasData(new SiteSettings
        {
            Id = 1,
            Phone = "+7 (495) 123-45-67",
            WorkingHours = "Ежедневно с 10:00 до 23:00",
            Address = "Москва, ул. Пиццевая, 12",
            Email = "hello@pizzadash.ru",
            DeliveryInfo = "Доставка 149 ₽, бесплатно от 1000 ₽",
            Instagram = "@pizzadash"
        });

        modelBuilder.Entity<Promotion>().HasData(
            new Promotion
            {
                Id = 1,
                Title = "−20 % на вторую пиццу",
                Description = "Закажите две пиццы и получите скидку 20 % на вторую. Скидка действует ежедневно до закрытия.",
                Badge = "Выгодно",
                DiscountPercent = 20,
                SortOrder = 1,
                IsActive = true
            },
            new Promotion
            {
                Id = 2,
                Title = "Бесплатная доставка от 1000 ₽",
                Description = "Соберите заказ от 1000 ₽ — привезём бесплатно в пределах города.",
                Badge = "Доставка",
                DiscountPercent = 0,
                SortOrder = 2,
                IsActive = true
            });
    }
}
