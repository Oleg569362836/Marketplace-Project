using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public class DeliveryOption
    {
        public int MethodId { get; set; }
        public string MethodName { get; set; } = string.Empty;
        public string MethodType { get; set; } = string.Empty; // Ground, WinterRoad, Drone
        public int EstimatedDaysMin { get; set; }
        public int EstimatedDaysMax { get; set; }
        public string Reason { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
    }

    public interface IDeliveryRouterService
    {
        Task<List<DeliveryOption>> GetAvailableMethodsAsync(int settlementId, bool isWinterSeason, double windSpeedMs, double visibilityKm);
    }
}