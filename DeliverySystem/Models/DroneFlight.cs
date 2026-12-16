namespace DeliverySystem.Models
{
    public class DroneFlight
    {
        public int Id { get; set; }
        public int DroneRouteId { get; set; }
        public DroneRoute? DroneRoute { get; set; }
        public string DroneId { get; set; } = string.Empty;
        public string Status { get; set; } = "Ожидает"; // Ожидает, В полёте, Завершён, Отменён
        public DateTime? PlannedDeparture { get; set; }
        public DateTime? ActualDeparture { get; set; }
        public DateTime? ActualArrival { get; set; }
        public string? OperatorId { get; set; }
        public ApplicationUser? Operator { get; set; }
    }
}