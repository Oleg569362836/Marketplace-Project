using DeliverySystem.Data;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

namespace DeliverySystem.Services
{
    public class DroneLogisticsService : IDroneLogisticsService
    {
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;

        public DroneLogisticsService(AppDbContext db, IHttpClientFactory httpClientFactory)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<DroneFlightCheckResult> CheckWeatherForFlightAsync(int zoneId)
        {
            var weather = await _db.WeatherConditions
                .Where(w => w.DeliveryZoneId == zoneId)
                .OrderByDescending(w => w.RecordedAt)
                .FirstOrDefaultAsync();

            if (weather == null)
                return new DroneFlightCheckResult { IsAllowed = false, Reason = "Нет данных о погоде" };

            if (weather.WindSpeedMs > 10)
                return new DroneFlightCheckResult { IsAllowed = false, Reason = $"Сильный ветер ({weather.WindSpeedMs:F1} м/с > 10 м/с)" };

            if (weather.VisibilityKm < 5)
                return new DroneFlightCheckResult { IsAllowed = false, Reason = $"Плохая видимость ({weather.VisibilityKm:F1} км < 5 км)" };

            return new DroneFlightCheckResult { IsAllowed = true, Reason = "Погода допускает полёт" };
        }

        public async Task<double> CalculateMaxRangeKmAsync(int droneRouteId)
        {
            var route = await _db.DroneRoutes
                .Include(r => r.DeliveryZone)
                .FirstOrDefaultAsync(r => r.Id == droneRouteId);

            if (route == null) return 0;

            return route.DistanceKm * 2 * 1.2;
        }

        public async Task<string> GetEraGlonassStatusAsync(int flightId)
        {
            var flight = await _db.DroneFlights
                .Include(f => f.DroneRoute)
                    .ThenInclude(r => r!.DeliveryZone)
                .FirstOrDefaultAsync(f => f.Id == flightId);

            if (flight == null)
                return $"ЭРА-ГЛОНАСС: полёт #{flightId} не найден";

            var lat = flight.DroneRoute?.DeliveryZone?.Latitude ?? 0;
            var lon = flight.DroneRoute?.DeliveryZone?.Longitude ?? 0;

            var eraUrl = Environment.GetEnvironmentVariable("ERA_GLONASS_URL");
            if (!string.IsNullOrWhiteSpace(eraUrl))
            {
                try
                {
                    var client = _httpClientFactory.CreateClient("EraGlonass");
                    var response = await client.PostAsJsonAsync($"{eraUrl.TrimEnd('/')}/flights/{flightId}/status", new
                    {
                        flightId = flight.Id,
                        droneId = flight.DroneId,
                        status = flight.Status,
                        latitude = lat,
                        longitude = lon
                    });
                    if (response.IsSuccessStatusCode)
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        return $"ЭРА-ГЛОНАСС: {body}";
                    }
                    return $"ЭРА-ГЛОНАСС: ошибка API ({response.StatusCode})";
                }
                catch (Exception ex)
                {
                    return $"ЭРА-ГЛОНАСС: ошибка вызова API — {ex.Message}";
                }
            }

            if (flight.Status == "В полёте")
                return $"ЭРА-ГЛОНАСС: полёт #{flightId} активен, координаты ({lat:F4}, {lon:F4}), дрон {flight.DroneId}, статус: {flight.Status}";

            return $"ЭРА-ГЛОНАСС: полёт #{flightId} — дрон {flight.DroneId}, статус: {flight.Status}";
        }
    }
}