# PizzaApi 🍕

Учебный проект «PizzaDash» — сервис доставки пиццы: серверное REST API на
**ASP.NET Core Web API (.NET 10)** и клиентское приложение на **React + Vite**.

## 🚀 Стек технологий

| Слой | Технологии |
| --- | --- |
| Серверная часть | C#, ASP.NET Core Web API (.NET 10), контроллеры |
| База данных | SQL Server (LocalDB) + EF Core 10.0.14 |
| Аутентификация | ASP.NET Core Identity (cookie) |
| Клиентская часть | React 18, Vite, React Router DOM |
| Тестирование | xUnit + EF Core InMemory |

## 📂 Структура решения

```
pizza.slnx                    — решение
pizza/                        — проект API (пространство имён PizzaApi)
  Controllers/                — PizzasController, OrdersController, AuthController
  DTOs/                       — объекты запросов и ответов
  Models/                     — Pizza, Order, OrderItem, OrderStatus, PagedResult
  Services/                   — PizzaService, OrderService (бизнес-правила)
  Data/                       — AppDbContext, AuthDbContext, миграции
  GlobalExceptionHandler.cs   — глобальная обработка ошибок (500 → ProblemDetails)
PizzaApi.Tests/               — тестовый проект xUnit (25 тестов)
frontend/                     — клиентское React-приложение (Vite)
  src/api, src/context, src/components, src/pages
```

## 🍕 Предметная область

**Основная сущность — `Pizza`**: `Name`, `Description`, `Price`, `DiameterCm`,
`IsVegetarian`, `IsAvailable`, `CreatedAt`.

**Связанная сущность — `Order`**: `CustomerName`, `CustomerPhone`, `Address`,
`Status`, `TotalPrice`, `CreatedAt` и коллекция позиций `OrderItem`
(`PizzaId`, `Quantity`, `UnitPrice` — цена фиксируется на момент оформления).

Бизнес-правила:
* цена пиццы больше нуля, диаметр 20–45 см, название уникально;
* заказ без позиций невозможен, количество одной пиццы — от 1 до 20;
* нельзя заказать недоступную пиццу;
* доставка 149 ₽, бесплатно при сумме заказа от 1000 ₽;
* цена пиццы копируется в позицию и не меняется при изменении меню;
* допустимые переходы статусов: `New → Cooking/Cancelled`,
  `Cooking → Delivering/Cancelled`, `Delivering → Completed`.

## 🔌 Основные эндпоинты API

| Endpoint | Метод | Описание | Доступ |
| --- | --- | --- | --- |
| `/api/pizzas` | GET | Меню: поиск, фильтры, пагинация | открытый |
| `/api/pizzas/{id}` | GET | Пицца по id | открытый |
| `/api/pizzas` | POST | Добавить пиццу | авторизован |
| `/api/pizzas/{id}` | PUT / DELETE | Изменить / удалить пиццу | авторизован |
| `/api/orders` | GET / POST | Список (фильтр+пагинация) / оформление | авторизован |
| `/api/orders/{id}/status` | PATCH | Смена статуса | авторизован |
| `/api/auth/register` | POST | Регистрация | открытый |
| `/api/auth/login` | POST | Вход | открытый |
| `/api/auth/me` | GET | Текущий пользователь | открытый |

## ⚙️ Запуск

1. Установите .NET SDK 10, Node.js LTS и SQL Server LocalDB.
2. Примените миграции:
   ```powershell
   dotnet ef database update --project pizza --context AppDbContext
   dotnet ef database update --project pizza --context AuthDbContext
   ```
3. Запустите API (http://localhost:5297):
   ```powershell
   dotnet run --project pizza --launch-profile http
   ```
4. В отдельном терминале запустите фронтенд (http://localhost:5173):
   ```powershell
   cd frontend
   npm install
   npm run dev
   ```
   Vite проксирует запросы `/api` на `http://localhost:5297`.

5. Тесты:
   ```powershell
   dotnet test
   ```

25 тестов проверяют валидацию меню, фильтрацию, поиск, пагинацию, расчёт
стоимости, бесплатную доставку, фиксацию цены, переходы статусов заказов
и удаление пицц/заказов.
