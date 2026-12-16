using DeliverySystem.Models;

namespace DeliverySystem.Services
{
    public interface IOperatorService
    {
        Task<bool> AssignOperatorToFlightAsync(int flightId, string operatorId);
        Task<List<DroneFlight>> GetFlightsForOperatorAsync(string operatorId);
    }
}