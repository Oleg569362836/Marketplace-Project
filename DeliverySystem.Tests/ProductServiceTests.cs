using DeliverySystem.Data;
using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeliverySystem.Tests
{
    public class ProductServiceTests
    {
        private AppDbContext CreateDb()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AppDbContext(options);
        }

        [Fact]
        public async Task CreateAsync_AddsProduct()
        {
            var db = CreateDb();
            var service = new ProductService(db);

            var product = new Product
            {
                Name = "Тест",
                Price = 100,
                WeightKg = 1,
                LengthCm = 10,
                WidthCm = 10,
                HeightCm = 10
            };

            var created = await service.CreateAsync(product);

            Assert.True(created.Id > 0);
            Assert.Equal(1, await db.Products.CountAsync());
        }

        [Fact]
        public async Task GetAllAsync_FiltersBySearchAndPrice()
        {
            var db = CreateDb();
            db.Products.AddRange(
                new Product { Name = "Яблоко", Price = 50, WeightKg = 1, LengthCm = 1, WidthCm = 1, HeightCm = 1 },
                new Product { Name = "Груша", Price = 150, WeightKg = 1, LengthCm = 1, WidthCm = 1, HeightCm = 1 },
                new Product { Name = "Яблочный сок", Price = 120, WeightKg = 1, LengthCm = 1, WidthCm = 1, HeightCm = 1 }
            );
            await db.SaveChangesAsync();

            var service = new ProductService(db);

            // 1) Только поиск (подстрока "Яблоч")
            var bySearch = await service.GetAllAsync("Яблоч");
            Assert.Single(bySearch);
            Assert.Equal("Яблочный сок", bySearch[0].Name);

            // 2) Только фильтр по цене 60–200 (Груша и Яблочный сок)
            var byPrice = await service.GetAllAsync(null, 60, 200);
            Assert.Equal(2, byPrice.Count);
        }
    }
}