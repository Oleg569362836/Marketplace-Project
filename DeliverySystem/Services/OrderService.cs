using DeliverySystem.Data;
using DeliverySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Services
{
    public class OrderService : IOrderService
    {
        private readonly AppDbContext _db;

        public OrderService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<Order> CreateOrderAsync(OrderRequest request)
        {
            if (request.Items == null || request.Items.Count == 0)
                throw new ArgumentException("Заказ не может быть пустым");

            var deliveryMethod = await _db.DeliveryMethods.FindAsync(request.DeliveryMethodId)
                ?? throw new InvalidOperationException($"Способ доставки {request.DeliveryMethodId} не найден");

            var order = new Order
            {
                UserId = request.UserId,
                DeliveryMethodId = request.DeliveryMethodId,
                DeliveryZoneId = request.DeliveryZoneId,
                Status = "Новый",
                CreatedAt = DateTime.UtcNow,
                Items = new List<OrderItem>()
            };

            decimal total = 0;

            foreach (var item in request.Items)
            {
                var product = await _db.Products.FindAsync(item.ProductId)
                    ?? throw new InvalidOperationException($"Товар {item.ProductId} не найден");

                if (item.Quantity <= 0)
                    throw new ArgumentException("Количество должно быть положительным");

                var orderItem = new OrderItem
                {
                    ProductId = product.Id,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                };

                total += product.Price * item.Quantity;
                order.Items.Add(orderItem);
            }

            order.TotalAmount = total;

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            return order;
        }

        public async Task<List<Order>> GetUserOrdersAsync(string userId)
        {
            return await _db.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.DeliveryMethod)
                .Include(o => o.DeliveryZone)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithDetailsAsync(int orderId)
        {
            return await _db.Orders
                .Include(o => o.DeliveryMethod)
                .Include(o => o.DeliveryZone)
                .Include(o => o.Items)
                    .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }
    }
}