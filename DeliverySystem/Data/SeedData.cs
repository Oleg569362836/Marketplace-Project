using DeliverySystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Data
{
    public static class SeedData
    {
        public static readonly string[] Roles = new[]
        {
            "Покупатель",
            "Продавец",
            "Администратор",
            "Оператор БАС",
            "Диспетчер логистики",
            "Водитель/курьер"
        };

        public static async Task InitializeAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var db = services.GetRequiredService<AppDbContext>();

            // Роли
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Тестовый покупатель
            const string buyerEmail = "buyer@example.com";
            if (await userManager.FindByEmailAsync(buyerEmail) == null)
            {
                var buyer = new ApplicationUser
                {
                    UserName = buyerEmail,
                    Email = buyerEmail,
                    EmailConfirmed = true,
                    FullName = "Тестовый покупатель",
                    RoleType = "Покупатель"
                };
                await userManager.CreateAsync(buyer, "Buyer123!");
                await userManager.AddToRoleAsync(buyer, "Покупатель");
            }

            // Зоны доставки
            if (!await db.DeliveryZones.AnyAsync())
            {
                db.DeliveryZones.AddRange(
                    new DeliveryZone { Name = "Центральный район", Latitude = 55.7558, Longitude = 37.6173, IsGroundAvailable = true, IsWinterRoadAvailable = true, IsDroneAvailable = true },
                    new DeliveryZone { Name = "Северный посёлок", Latitude = 59.9343, Longitude = 30.3351, IsGroundAvailable = true, IsWinterRoadAvailable = true, IsDroneAvailable = true },
                    new DeliveryZone { Name = "Отдалённый север", Latitude = 65.0, Longitude = 40.0, IsGroundAvailable = false, IsWinterRoadAvailable = true, IsDroneAvailable = true },
                    new DeliveryZone { Name = "Труднодоступный район", Latitude = 70.0, Longitude = 45.0, IsGroundAvailable = true, IsWinterRoadAvailable = false, IsDroneAvailable = false }
                );
                await db.SaveChangesAsync();
            }

            // Способы доставки
            if (!await db.DeliveryMethods.AnyAsync())
            {
                db.DeliveryMethods.AddRange(
                    new DeliveryMethod { Name = "Наземная доставка", Type = "Ground", EstimatedDaysMin = 3, EstimatedDaysMax = 5, IsAvailable = true },
                    new DeliveryMethod { Name = "Зимник (сезонно)", Type = "WinterRoad", EstimatedDaysMin = 5, EstimatedDaysMax = 7, IsAvailable = true },
                    new DeliveryMethod { Name = "БАС (дрон)", Type = "Drone", EstimatedDaysMin = 1, EstimatedDaysMax = 2, IsAvailable = true }
                );
                await db.SaveChangesAsync();
            }

            // Товары
            if (!await db.Products.AnyAsync())
            {
                db.Products.AddRange(
                    new Product { Name = "Тёплый зимний костюм", Description = "Категория: Одежда. Утеплённый костюм для севера", Price = 8900, WeightKg = 2.5, LengthCm = 40, WidthCm = 30, HeightCm = 15 },
                    new Product { Name = "Примус газовый", Description = "Категория: Туризм. Газовый примус для готовки", Price = 1290, WeightKg = 0.8, LengthCm = 20, WidthCm = 15, HeightCm = 10 },
                    new Product { Name = "Термос 2 л", Description = "Категория: Для дома. Нержавеющий термос 2 литра", Price = 2490, WeightKg = 1.2, LengthCm = 30, WidthCm = 12, HeightCm = 12 },
                    new Product { Name = "Аптечка экстренная", Description = "Категория: Аптеки. Полный набор для похода", Price = 3200, WeightKg = 0.9, LengthCm = 25, WidthCm = 18, HeightCm = 8 },
                    new Product { Name = "Снегоступы", Description = "Категория: Туризм. Лёгкие снегоступы для передвижения", Price = 5400, WeightKg = 1.5, LengthCm = 70, WidthCm = 20, HeightCm = 10 },
                    new Product { Name = "Продуктовый набор №1", Description = "Категория: Продукты. Набор на 3 дня", Price = 2100, WeightKg = 4.0, LengthCm = 40, WidthCm = 30, HeightCm = 20 }
                );
                await db.SaveChangesAsync();
            }

            // Наземные маршруты
            if (!await db.GroundRoutes.AnyAsync())
            {
                var zones = await db.DeliveryZones.ToListAsync();
                var ground = new List<GroundRoute>();
                foreach (var z in zones.Where(z => z.IsGroundAvailable))
                {
                    ground.Add(new GroundRoute { Name = $"Маршрут в {z.Name}", DeliveryZoneId = z.Id, DistanceKm = 50 + z.Id * 25, EstimatedHours = 2 + z.Id, IsActive = true });
                }
                db.GroundRoutes.AddRange(ground);
                await db.SaveChangesAsync();
            }

            // Зимники
            if (!await db.WinterRoads.AnyAsync())
            {
                var zones = await db.DeliveryZones.ToListAsync();
                db.WinterRoads.AddRange(
                    new WinterRoad { Name = "Зимник №1", DeliveryZoneId = zones[0].Id, Status = "Открыт", MaxWeightKg = 15000, UpdatedAt = DateTime.UtcNow },
                    new WinterRoad { Name = "Зимник №2", DeliveryZoneId = zones[1].Id, Status = "Ограничен", MaxWeightKg = 5000, UpdatedAt = DateTime.UtcNow },
                    new WinterRoad { Name = "Зимник №3", DeliveryZoneId = zones[2].Id, Status = "Закрыт", MaxWeightKg = 0, UpdatedAt = DateTime.UtcNow }
                );
                await db.SaveChangesAsync();
            }

            // Дрон-маршруты
            if (!await db.DroneRoutes.AnyAsync())
            {
                var zones = await db.DeliveryZones.ToListAsync();
                var drone = new List<DroneRoute>();
                foreach (var z in zones.Where(z => z.IsDroneAvailable))
                {
                    drone.Add(new DroneRoute { Name = $"Дрон-маршрут в {z.Name}", DeliveryZoneId = z.Id, DistanceKm = 20 + z.Id * 10, MaxPayloadKg = 5, IsActive = true });
                }
                db.DroneRoutes.AddRange(drone);
                await db.SaveChangesAsync();
            }

            // Погода
            if (!await db.WeatherConditions.AnyAsync())
            {
                var zones = await db.DeliveryZones.ToListAsync();
                db.WeatherConditions.AddRange(
                    new WeatherCondition { DeliveryZoneId = zones[0].Id, TemperatureC = -10, WindSpeedMs = 5, VisibilityKm = 10, IsDroneFlightAllowed = true, RecordedAt = DateTime.UtcNow },
                    new WeatherCondition { DeliveryZoneId = zones[1].Id, TemperatureC = -15, WindSpeedMs = 12, VisibilityKm = 6, IsDroneFlightAllowed = false, RecordedAt = DateTime.UtcNow },
                    new WeatherCondition { DeliveryZoneId = zones[2].Id, TemperatureC = -25, WindSpeedMs = 7, VisibilityKm = 8, IsDroneFlightAllowed = true, RecordedAt = DateTime.UtcNow }
                );
                await db.SaveChangesAsync();
            }
        }
    }
}