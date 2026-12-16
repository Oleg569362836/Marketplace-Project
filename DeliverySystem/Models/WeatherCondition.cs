namespace DeliverySystem.Models
{
    public class WeatherCondition
    {
        public int Id { get; set; }
        public int DeliveryZoneId { get; set; }
        public DeliveryZone? DeliveryZone { get; set; }
        public double TemperatureC { get; set; }
        public double WindSpeedMs { get; set; }
        public double VisibilityKm { get; set; }
        public bool IsDroneFlightAllowed { get; set; }
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    }
}