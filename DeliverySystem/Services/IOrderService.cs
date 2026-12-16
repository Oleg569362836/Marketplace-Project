using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public class OrderRequest
    {
        public string UserId { get; set; } = string.Empty;
        public int DeliveryMethodId { get; set; }
        public int? DeliveryZoneId { get; set; }
        public List<OrderItemRequest> Items { get; set; } = new();
    }

    public class OrderItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(OrderRequest request);
        Task<List<Order>> GetUserOrdersAsync(string userId);
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
    }
}