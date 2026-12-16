using DeliverySystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products => Set<Product>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<DeliveryMethod> DeliveryMethods => Set<DeliveryMethod>();
        public DbSet<DeliveryZone> DeliveryZones => Set<DeliveryZone>();
        public DbSet<GroundRoute> GroundRoutes => Set<GroundRoute>();
        public DbSet<WinterRoad> WinterRoads => Set<WinterRoad>();
        public DbSet<DroneRoute> DroneRoutes => Set<DroneRoute>();
        public DbSet<DroneFlight> DroneFlights => Set<DroneFlight>();
        public DbSet<WeatherCondition> WeatherConditions => Set<WeatherCondition>();
    }
}