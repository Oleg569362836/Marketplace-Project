namespace DeliverySystem.Models
{
    public class DeliveryMethod
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // Ground, WinterRoad, Drone
        public int EstimatedDaysMin { get; set; }
        public int EstimatedDaysMax { get; set; }
        public bool IsAvailable { get; set; } = true;

        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}