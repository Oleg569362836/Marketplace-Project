# Настроенная система Identity с ролями (этап 2.3)

## Общее описание

В проекте настроена система аутентификации и авторизации на базе **ASP.NET Core Identity** с поддержкой ролей.  
Пользователи хранятся в таблице `AspNetUsers`, роли — в `AspNetRoles`, связь пользователь–роль — в `AspNetUserRoles`.  
При первом запуске автоматически создаются 6 ролей и тестовый покупатель `buyer@example.com` / `Buyer123!`.

---

## Где именно на GitHub находится код системы Identity

Репозиторий: https://github.com/Oleg569362836/Marketplace-Project

### 1. Папка `DeliverySystem/Data`

Открыть:  
https://github.com/Oleg569362836/Marketplace-Project/tree/main/DeliverySystem/Data

Здесь:

- **`AppDbContext.cs`** — `public class AppDbContext : IdentityDbContext<ApplicationUser>` (наследование от `IdentityDbContext`).
- **`SeedData.cs`** — массив `Roles` из 6 ролей и создание тестового пользователя `buyer@example.com` (через `RoleManager` и `UserManager`).

### 2. Файл `DeliverySystem/Program.cs`

Открыть:  
https://github.com/Oleg569362836/Marketplace-Project/blob/main/DeliverySystem/Program.cs

Здесь:

- `builder.Services.AddDefaultIdentity<ApplicationUser>(...) .AddRoles<IdentityRole>() .AddEntityFrameworkStores<AppDbContext>();`
- вызов `await SeedData.InitializeAsync(scope.ServiceProvider);`

### 3. Папка `DeliverySystem/Models`

Открыть:  
https://github.com/Oleg569362836/Marketplace-Project/tree/main/DeliverySystem/Models

Здесь:

- **`ApplicationUser.cs`** — `public class ApplicationUser : IdentityUser` (расширенная модель пользователя).

### 4. Папка `DeliverySystem/Migrations`

Открыть:  
https://github.com/Oleg569362836/Marketplace-Project/tree/main/DeliverySystem/Migrations

Здесь:

- **`20261215233817_InitialIdentity.cs`** — миграция, которая создаёт таблицы `AspNetRoles`, `AspNetUsers`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `AspNetUserLogins`, `AspNetUserTokens`.

### 5. Файл `DeliverySystem/DeliverySystem.csproj`

Открыть:  
https://github.com/Oleg569362836/Marketplace-Project/blob/main/DeliverySystem/DeliverySystem.csproj

Здесь подключены пакеты:

- `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
- `Microsoft.AspNetCore.Identity.UI`

### 6. Контроллеры, где Identity используется

- `DeliverySystem/Controllers/AccountController.cs` — `UserManager<ApplicationUser>` для получения текущего пользователя.
- `DeliverySystem/Controllers/CartController.cs` — `UserManager<ApplicationUser>` при оформлении заказа.

---

## Итого — где смотреть

| Что | Где на GitHub |
|-----|----------------|
| Настройка Identity и ролей | `DeliverySystem/Program.cs` |
| Модель пользователя | `DeliverySystem/Models/ApplicationUser.cs` |
| Контекст БД | `DeliverySystem/Data/AppDbContext.cs` |
| Роли и тестовый пользователь | `DeliverySystem/Data/SeedData.cs` |
| Таблицы Identity (миграция) | `DeliverySystem/Migrations/20261215233817_InitialIdentity.cs` |
| Пакеты Identity | `DeliverySystem/DeliverySystem.csproj` |
| Использование в контроллерах | `Controllers/AccountController.cs`, `Controllers/CartController.cs` |

---

## Реализованные роли

| Роль | Назначение |
|------|------------|
| Покупатель | Просмотр витрины, каталога, оформление заказов, личный кабинет с историей заказов |
| Продавец | Управление товарами (добавление, удаление), указание веса и габаритов |
| Администратор | Управление пользователями и ролями |
| Оператор БАС | Панель оператора БАС: полётные задания, статус дронов, журнал полётов |
| Диспетчер логистики | Панель диспетчера: карта маршрутов, очередь доставки, погода, статус зимников |
| Водитель/курьер | Выполнение наземных и зимних доставок |

---

## Тестовый пользователь

- Email: `buyer@example.com`
- Пароль: `Buyer123!`
- Роль: `Покупатель`

---

## Проверка

1. Запустить проект: `dotnet run`.
2. Открыть `http://localhost:5041`.
3. При первом старте роли и тестовый покупатель создаются автоматически.
4. Проверить в `deliverysystem.db` таблицу `AspNetRoles` — 6 строк.
5. В таблице `AspNetUsers` — пользователь `buyer@example.com`.
6. В таблице `AspNetUserRoles` — связь покупателя с ролью «Покупатель».
