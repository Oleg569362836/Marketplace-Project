using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public class WeightCheckResult
    {
        public bool IsAllowed { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public interface IGroundLogisticsService
    {
        Task<List<GroundRoute>> GetRoutesForZoneAsync(int zoneId);
        Task<WinterRoad?> GetWinterRoadStatusAsync(int zoneId);
        Task<WeightCheckResult> CheckWeightAndDimensionsAsync(int routeId, double weightKg, double lengthCm, double widthCm, double heightCm);
    }
}