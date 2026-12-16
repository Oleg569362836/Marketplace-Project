namespace DeliverySystem.Models
{
    public class DroneRoute
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DeliveryZoneId { get; set; }
        public DeliveryZone? DeliveryZone { get; set; }
        public double DistanceKm { get; set; }
        public double MaxPayloadKg { get; set; }
        public bool IsActive { get; set; } = true;
    }
}