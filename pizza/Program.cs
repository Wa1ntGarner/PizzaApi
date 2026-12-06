using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PizzaApi;
using PizzaApi.Data;
using PizzaApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// CORS для React-клиента: в разработке Vite запускается на http://localhost:5173,
// поэтому политика разрешает запросы с этого источника вместе с cookie.
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactClient", policy => policy
        .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials());
});

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Не найдена строка подключения DefaultConnection.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AuthDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

    options.Events.OnRedirectToLogin = context =>
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };

    options.Events.OnRedirectToAccessDenied = context =>
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

builder.Services.AddAuthorization();

builder.Services.AddScoped<IPizzaService, PizzaService>();
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// При запуске в контейнере структура БД создаётся миграциями EF Core.
// Локально при разработке миграции применяются вручную, поэтому флаг выключен.
if (app.Configuration.GetValue<bool>("ApplyMigrations"))
{
    using var scope = app.Services.CreateScope();
    var appDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var authDb = scope.ServiceProvider.GetRequiredService<AuthDbContext>();

    // SQL Server в контейнере поднимается дольше API — пробуем подключиться несколько раз.
    for (var attempt = 1; attempt <= 15; attempt++)
    {
        try
        {
            appDb.Database.Migrate();
            authDb.Database.Migrate();

            // Роли и учётная запись администратора создаются один раз при первом запуске.
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            foreach (var role in new[] { "Admin", "Client" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            const string adminEmail = "admin@pizzadash.ru";
            if (await userManager.FindByEmailAsync(adminEmail) is null)
            {
                var adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail };
                await userManager.CreateAsync(adminUser, "Admin12345!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
                app.Logger.LogInformation("Создан администратор {Email}.", adminEmail);
            }

            app.Logger.LogInformation("Миграции применены (попытка {Attempt}).", attempt);
            break;
        }
        catch (Exception ex) when (attempt < 15)
        {
            app.Logger.LogWarning("База данных недоступна (попытка {Attempt}): {Message}", attempt, ex.Message);
            Thread.Sleep(TimeSpan.FromSeconds(4));
        }
    }
}

// загруженные картинки пицц лежат в wwwroot/uploads и отдаются статикой
app.UseStaticFiles();

app.UseExceptionHandler();
app.UseCors("ReactClient");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

/// <summary>
/// Точка входа, доступная тестовому проекту для интеграционных проверок.
/// </summary>
public partial class Program
{
}

