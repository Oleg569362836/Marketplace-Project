using DeliverySystem.Models;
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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Product
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
            builder.Entity<Product>()
                .HasOne(p => p.Seller)
                .WithMany()
                .HasForeignKey(p => p.SellerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Order
            builder.Entity<Order>()
                .Property(o => o.TotalAmount)
                .HasColumnType("decimal(18,2)");
            builder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Order>()
                .HasOne(o => o.DeliveryMethod)
                .WithMany(dm => dm.Orders)
                .HasForeignKey(o => o.DeliveryMethodId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Order>()
                .HasOne(o => o.DeliveryZone)
                .WithMany()
                .HasForeignKey(o => o.DeliveryZoneId)
                .OnDelete(DeleteBehavior.SetNull);

            // OrderItem
            builder.Entity<OrderItem>()
                .Property(i => i.UnitPrice)
                .HasColumnType("decimal(18,2)");
            builder.Entity<OrderItem>()
                .HasOne(i => i.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<OrderItem>()
                .HasOne(i => i.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(i => i.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // DeliveryZone / GroundRoute / WinterRoad / DroneRoute
            builder.Entity<GroundRoute>()
                .HasOne(r => r.DeliveryZone)
                .WithMany()
                .HasForeignKey(r => r.DeliveryZoneId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<WinterRoad>()
                .HasOne(r => r.DeliveryZone)
                .WithMany()
                .HasForeignKey(r => r.DeliveryZoneId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<DroneRoute>()
                .HasOne(r => r.DeliveryZone)
                .WithMany()
                .HasForeignKey(r => r.DeliveryZoneId)
                .OnDelete(DeleteBehavior.Cascade);

            // DroneFlight
            builder.Entity<DroneFlight>()
                .HasOne(f => f.DroneRoute)
                .WithMany()
                .HasForeignKey(f => f.DroneRouteId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<DroneFlight>()
                .HasOne(f => f.Operator)
                .WithMany()
                .HasForeignKey(f => f.OperatorId)
                .OnDelete(DeleteBehavior.SetNull);

            // WeatherCondition
            builder.Entity<WeatherCondition>()
                .HasOne(w => w.DeliveryZone)
                .WithMany()
                .HasForeignKey(w => w.DeliveryZoneId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}