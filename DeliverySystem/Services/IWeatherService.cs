using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public interface IWeatherService
    {
        Task<WeatherCondition?> GetLatestForZoneAsync(int zoneId);
        Task<WeatherCondition> RecordWeatherAsync(WeatherCondition condition);
        Task<WeatherCondition> FetchAndSaveWeatherAsync(int zoneId);
    }
}