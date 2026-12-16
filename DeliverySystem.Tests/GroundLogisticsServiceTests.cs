using DeliverySystem.Data;
using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeliverySystem.Tests
{
    public class GroundLogisticsServiceTests
    {
        private AppDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CheckWeightAndDimensionsAsync_TooHeavy_ReturnsFalse()
        {
            var db = CreateDb();
            var zone = new DeliveryZone { Name = "Зона", Latitude = 55, Longitude = 37 };
            var route = new GroundRoute { Name = "Маршрут", DeliveryZone = zone, DistanceKm = 100, EstimatedHours = 3, IsActive = true };
            db.GroundRoutes.Add(route);
            await db.SaveChangesAsync();

            var service = new GroundLogisticsService(db);
            var result = await service.CheckWeightAndDimensionsAsync(route.Id, 25000, 100, 100, 100);

            Assert.False(result.IsAllowed);
            Assert.Contains("вес", result.Reason, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task CheckWeightAndDimensionsAsync_Valid_ReturnsTrue()
        {
            var db = CreateDb();
            var zone = new DeliveryZone { Name = "Зона", Latitude = 55, Longitude = 37 };
            var route = new GroundRoute { Name = "Маршрут", DeliveryZone = zone, DistanceKm = 100, EstimatedHours = 3, IsActive = true };
            db.GroundRoutes.Add(route);
            await db.SaveChangesAsync();

            var service = new GroundLogisticsService(db);
            var result = await service.CheckWeightAndDimensionsAsync(route.Id, 1000, 200, 100, 100);

            Assert.True(result.IsAllowed);
        }
    }
}