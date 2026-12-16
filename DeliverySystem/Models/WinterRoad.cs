namespace DeliverySystem.Models
{
    public class WinterRoad
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DeliveryZoneId { get; set; }
        public DeliveryZone? DeliveryZone { get; set; }
        public string Status { get; set; } = "Открыт"; // Открыт, Ограничен, Закрыт
        public double MaxWeightKg { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}