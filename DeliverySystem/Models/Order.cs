namespace DeliverySystem.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Новый";
        public decimal TotalAmount { get; set; }

        public int DeliveryMethodId { get; set; }
        public DeliveryMethod? DeliveryMethod { get; set; }

        public int? DeliveryZoneId { get; set; }
        public DeliveryZone? DeliveryZone { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}