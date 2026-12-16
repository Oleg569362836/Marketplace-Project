using DeliverySystem.Data;
using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace DeliverySystem.Tests
{
    public class DroneLogisticsServiceTests
    {
        private AppDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CheckWeatherForFlightAsync_StrongWind_ReturnsFalse()
        {
            var db = CreateDb();
            var zone = new DeliveryZone { Name = "Зона", Latitude = 55, Longitude = 37 };
            db.DeliveryZones.Add(zone);
            db.WeatherConditions.Add(new WeatherCondition
            {
                DeliveryZone = zone,
                TemperatureC = -5,
                WindSpeedMs = 15,
                VisibilityKm = 10,
                IsDroneFlightAllowed = false,
                RecordedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();

            var httpFactory = new Mock<IHttpClientFactory>();
            var service = new DroneLogisticsService(db, httpFactory.Object);

            var result = await service.CheckWeatherForFlightAsync(zone.Id);

            Assert.False(result.IsAllowed);
            Assert.Contains("ветер", result.Reason, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task CalculateMaxRangeKmAsync_ReturnsExpected()
        {
            var db = CreateDb();
            var zone = new DeliveryZone { Name = "Зона", Latitude = 55, Longitude = 37 };
            var route = new DroneRoute { Name = "Маршрут", DeliveryZone = zone, DistanceKm = 10, MaxPayloadKg = 5, IsActive = true };
            db.DroneRoutes.Add(route);
            await db.SaveChangesAsync();

            var httpFactory = new Mock<IHttpClientFactory>();
            var service = new DroneLogisticsService(db, httpFactory.Object);

            var range = await service.CalculateMaxRangeKmAsync(route.Id);

            Assert.Equal(24, range, 3);
        }
    }
}