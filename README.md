# Marketplace-Project — Мультимодальная доставка

Учебный проект: интернет-магазин с мультимодальной логистикой (наземная доставка, зимники, БАС/дроны).

## Стек
- ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10 + SQLite
- ASP.NET Core Identity (роли: Покупатель, Продавец, Администратор, Оператор БАС, Диспетчер логистики, Водитель/курьер)
- xUnit + Moq (unit-тесты)
- Swagger (документация API)

## Структура
- `DeliverySystem/` — веб-приложение (MVC + API)
- `DeliverySystem.Tests/` — unit-тесты
- `docs/` — документация, ER-диаграмма, UML, макеты UI/UX (`docs/ui-mockups`)

## Как запустить на новом ПК

1. Установить [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (x64).
2. Установить инструмент EF Core (один раз):
   ```powershell
   dotnet tool install --global dotnet-ef --version 10.0.0
