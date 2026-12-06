# WebApplication3 - учебный проект

Магазин с заказами на ASP.NET Core MVC + Web API. Слои: Domain, Application, Infrastructure, Web, Api.

## Запуск

```powershell
cd WebApplication3
dotnet run
```

Приложение откроется на `http://localhost:5208`. Если порт занят, поменяйте его в `Properties/launchSettings.json`.

В Visual Studio можно открыть `WebApplication3.sln` и нажать F5.

## Что внутри

- `Domain` - сущности Customer, Product, Order, OrderItem.
- `Application` - use cases и интерфейсы репозиториев.
- `Infrastructure` - EF Core контекст, репозитории, настройка моделей из `entity-config.json`.
- `Web` - MVC контроллер и представления.
- `Api` - JSON API для заказов.

## Тестовые данные

При старте создаются клиент и три товара:

- клиент: `student@example.com`
- товары: Клавиатура, Мышь, Монитор

База данных - EF Core InMemory, поэтому данные живут до перезапуска приложения.

## Страницы

- `/` - главная
- `/Orders/Create` - создать заказ
- `/Orders/Details/{id}` - посмотреть заказ и отменить его

## API

- `POST /api/orders` - создать заказ
- `GET /api/orders/{id}` - получить заказ
- `POST /api/orders/{id}/cancel` - отменить заказ

Пример тела запроса:

```json
{
  "customerEmail": "student@example.com",
  "items": [
    { "productId": "...", "quantity": 1 }
  ]
}
```
