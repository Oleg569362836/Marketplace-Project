using DeliverySystem.Data;
using DeliverySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Services
{
    public class GroundLogisticsService : IGroundLogisticsService
    {
        private readonly AppDbContext _db;

        public GroundLogisticsService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<GroundRoute>> GetRoutesForZoneAsync(int zoneId)
        {
            return await _db.GroundRoutes
                .Where(r => r.DeliveryZoneId == zoneId && r.IsActive)
                .ToListAsync();
        }

        public async Task<WinterRoad?> GetWinterRoadStatusAsync(int zoneId)
        {
            return await _db.WinterRoads
                .FirstOrDefaultAsync(w => w.DeliveryZoneId == zoneId);
        }

        public async Task<WeightCheckResult> CheckWeightAndDimensionsAsync(int routeId, double weightKg, double lengthCm, double widthCm, double heightCm)
        {
            var route = await _db.GroundRoutes.FindAsync(routeId);
            if (route == null)
                return new WeightCheckResult { IsAllowed = false, Reason = "Маршрут не найден" };

            const double maxWeight = 20000;
            const double maxLength = 1200;
            const double maxWidth = 250;
            const double maxHeight = 300;

            if (weightKg > maxWeight)
                return new WeightCheckResult { IsAllowed = false, Reason = $"Превышен вес ({weightKg:F1} кг > {maxWeight} кг)" };

            if (lengthCm > maxLength || widthCm > maxWidth || heightCm > maxHeight)
                return new WeightCheckResult { IsAllowed = false, Reason = "Превышены допустимые габариты" };

            return new WeightCheckResult { IsAllowed = true, Reason = "Весогабаритный контроль пройден" };
        }
    }
}