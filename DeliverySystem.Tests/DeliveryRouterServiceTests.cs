using DeliverySystem.Data;
using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeliverySystem.Tests
{
    public class DeliveryRouterServiceTests
    {
        private AppDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task GetAvailableMethodsAsync_DroneBlockedByWeather()
        {
            var db = CreateDb();
            var zone = new DeliveryZone { Name = "Зона 1", Latitude = 55, Longitude = 37, IsGroundAvailable = true, IsWinterRoadAvailable = false, IsDroneAvailable = true };
            db.DeliveryZones.Add(zone);
            db.DeliveryMethods.AddRange(
                new DeliveryMethod { Name = "Наземная", Type = "Ground", EstimatedDaysMin = 3, EstimatedDaysMax = 5, IsAvailable = true },
                new DeliveryMethod { Name = "Дрон", Type = "Drone", EstimatedDaysMin = 1, EstimatedDaysMax = 2, IsAvailable = true }
            );
            await db.SaveChangesAsync();

            var service = new DeliveryRouterService(db);
            var result = await service.GetAvailableMethodsAsync(zone.Id, false, windSpeedMs: 15, visibilityKm: 10);

            var drone = result.FirstOrDefault(r => r.MethodType == "Drone");
            Assert.NotNull(drone);
            Assert.False(drone.IsAvailable);
            Assert.Contains("погоды", drone.Reason);
        }

        [Fact]
        public async Task GetAvailableMethodsAsync_WinterRoadUnavailableInSummer()
        {
            var db = CreateDb();
            var zone = new DeliveryZone { Name = "Зона 2", Latitude = 60, Longitude = 30, IsGroundAvailable = true, IsWinterRoadAvailable = true, IsDroneAvailable = false };
            db.DeliveryZones.Add(zone);
            db.DeliveryMethods.Add(new DeliveryMethod { Name = "Зимник", Type = "WinterRoad", EstimatedDaysMin = 5, EstimatedDaysMax = 7, IsAvailable = true });
            await db.SaveChangesAsync();

            var service = new DeliveryRouterService(db);
            var result = await service.GetAvailableMethodsAsync(zone.Id, isWinterSeason: false, windSpeedMs: 5, visibilityKm: 10);

            var winter = result.FirstOrDefault(r => r.MethodType == "WinterRoad");
            Assert.NotNull(winter);
            Assert.False(winter.IsAvailable);
        }
    }
}