using DeliverySystem.Data;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Services
{
    public class DeliveryRouterService : IDeliveryRouterService
    {
        private readonly AppDbContext _db;

        public DeliveryRouterService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<DeliveryOption>> GetAvailableMethodsAsync(int settlementId, bool isWinterSeason, double windSpeedMs, double visibilityKm)
        {
            var zone = await _db.DeliveryZones.FirstOrDefaultAsync(z => z.Id == settlementId);
            if (zone == null)
                throw new InvalidOperationException($"Населённый пункт {settlementId} не найден");

            var methods = await _db.DeliveryMethods.ToListAsync();
            var result = new List<DeliveryOption>();

            var ground = methods.FirstOrDefault(m => m.Type == "Ground");
            if (ground != null)
            {
                result.Add(new DeliveryOption
                {
                    MethodId = ground.Id,
                    MethodName = ground.Name,
                    MethodType = ground.Type,
                    EstimatedDaysMin = ground.EstimatedDaysMin,
                    EstimatedDaysMax = ground.EstimatedDaysMax,
                    IsAvailable = zone.IsGroundAvailable && ground.IsAvailable,
                    Reason = zone.IsGroundAvailable ? "Доступно круглый год" : "Наземная доставка в этот район недоступна"
                });
            }

            var winter = methods.FirstOrDefault(m => m.Type == "WinterRoad");
            if (winter != null)
            {
                bool available = isWinterSeason && zone.IsWinterRoadAvailable && winter.IsAvailable;
                result.Add(new DeliveryOption
                {
                    MethodId = winter.Id,
                    MethodName = winter.Name,
                    MethodType = winter.Type,
                    EstimatedDaysMin = winter.EstimatedDaysMin,
                    EstimatedDaysMax = winter.EstimatedDaysMax,
                    IsAvailable = available,
                    Reason = available
                        ? "Сезон зимников открыт"
                        : (!isWinterSeason ? "Зимники работают только в зимний сезон" : "Зимник в этот район закрыт")
                });
            }

            var drone = methods.FirstOrDefault(m => m.Type == "Drone");
            if (drone != null)
            {
                bool weatherOk = windSpeedMs <= 10 && visibilityKm >= 5;
                bool available = weatherOk && zone.IsDroneAvailable && drone.IsAvailable;

                result.Add(new DeliveryOption
                {
                    MethodId = drone.Id,
                    MethodName = drone.Name,
                    MethodType = drone.Type,
                    EstimatedDaysMin = drone.EstimatedDaysMin,
                    EstimatedDaysMax = drone.EstimatedDaysMax,
                    IsAvailable = available,
                    Reason = !weatherOk
                        ? "Полёты БАС запрещены из-за погоды"
                        : (!zone.IsDroneAvailable ? "Доставка дронами в этот район недоступна" : "Доступно при погоде")
                });
            }

            return result;
        }
    }
}