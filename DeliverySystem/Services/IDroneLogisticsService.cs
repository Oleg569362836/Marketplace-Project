namespace DeliverySystem.Services
{
    public class DroneFlightCheckResult
    {
        public bool IsAllowed { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public interface IDroneLogisticsService
    {
        Task<DroneFlightCheckResult> CheckWeatherForFlightAsync(int zoneId);
        Task<double> CalculateMaxRangeKmAsync(int droneRouteId);
        Task<string> GetEraGlonassStatusAsync(int flightId);
    }
}