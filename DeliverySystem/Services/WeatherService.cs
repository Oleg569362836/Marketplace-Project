using DeliverySystem.Data;
using DeliverySystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace DeliverySystem.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;

        public WeatherService(AppDbContext db, IHttpClientFactory httpClientFactory)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<WeatherCondition?> GetLatestForZoneAsync(int zoneId)
        {
            return await _db.WeatherConditions
                .Where(w => w.DeliveryZoneId == zoneId)
                .OrderByDescending(w => w.RecordedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<WeatherCondition> RecordWeatherAsync(WeatherCondition condition)
        {
            _db.WeatherConditions.Add(condition);
            await _db.SaveChangesAsync();
            return condition;
        }

        public async Task<WeatherCondition> FetchAndSaveWeatherAsync(int zoneId)
        {
            var zone = await _db.DeliveryZones.FindAsync(zoneId)
                ?? throw new InvalidOperationException($"Зона {zoneId} не найдена");

            var client = _httpClientFactory.CreateClient("OpenMeteo");
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={zone.Latitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&longitude={zone.Longitude.ToString(System.Globalization.CultureInfo.InvariantCulture)}&current_weather=true";

            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            var current = doc.RootElement.GetProperty("current_weather");

            var temp = current.GetProperty("temperature").GetDouble();
            var wind = current.GetProperty("windspeed").GetDouble();
            var visibility = 10.0;

            var condition = new WeatherCondition
            {
                DeliveryZoneId = zoneId,
                TemperatureC = temp,
                WindSpeedMs = wind,
                VisibilityKm = visibility,
                IsDroneFlightAllowed = wind <= 10 && visibility >= 5,
                RecordedAt = DateTime.UtcNow
            };

            _db.WeatherConditions.Add(condition);
            await _db.SaveChangesAsync();

            return condition;
        }
    }
}