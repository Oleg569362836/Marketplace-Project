using DeliverySystem.Data;
using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeliverySystem.Tests
{
    public class OrderServiceTests
    {
        private AppDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateOrderAsync_CalculatesTotalAndItems()
        {
            var db = CreateDb();
            var method = new DeliveryMethod { Name = "Наземная", Type = "Ground", EstimatedDaysMin = 3, EstimatedDaysMax = 5, IsAvailable = true };
            var product = new Product { Name = "Товар", Price = 200, WeightKg = 1, LengthCm = 1, WidthCm = 1, HeightCm = 1 };
            db.DeliveryMethods.Add(method);
            db.Products.Add(product);
            await db.SaveChangesAsync();

            var service = new OrderService(db);
            var order = await service.CreateOrderAsync(new OrderRequest
            {
                UserId = "user-1",
                DeliveryMethodId = method.Id,
                DeliveryZoneId = null,
                Items = new List<OrderItemRequest> { new() { ProductId = product.Id, Quantity = 3 } }
            });

            Assert.Equal(600, order.TotalAmount);
            Assert.Single(order.Items);
            Assert.Equal(3, order.Items.First().Quantity);
        }

        [Fact]
        public async Task CreateOrderAsync_EmptyItems_Throws()
        {
            var db = CreateDb();
            var service = new OrderService(db);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.CreateOrderAsync(new OrderRequest { UserId = "user-1", DeliveryMethodId = 1, Items = new() }));
        }
    }
}