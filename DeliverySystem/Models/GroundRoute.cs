namespace DeliverySystem.Models
{
    public class GroundRoute
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int DeliveryZoneId { get; set; }
        public DeliveryZone? DeliveryZone { get; set; }
        public double DistanceKm { get; set; }
        public int EstimatedHours { get; set; }
        public bool IsActive { get; set; } = true;
    }
}