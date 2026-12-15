namespace DeliverySystem.Models
{
    public class DeliveryZone
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsWinterRoadAvailable { get; set; }
        public bool IsDroneAvailable { get; set; }
        public bool IsGroundAvailable { get; set; } = true;
    }
}