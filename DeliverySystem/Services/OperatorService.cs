using DeliverySystem.Data;
using DeliverySystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Services
{
    public class OperatorService : IOperatorService
    {
        private readonly AppDbContext _db;

        public OperatorService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<bool> AssignOperatorToFlightAsync(int flightId, string operatorId)
        {
            var flight = await _db.DroneFlights.FindAsync(flightId);
            if (flight == null) return false;

            flight.OperatorId = operatorId;
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<DroneFlight>> GetFlightsForOperatorAsync(string operatorId)
        {
            return await _db.DroneFlights
                .Where(f => f.OperatorId == operatorId)
                .Include(f => f.DroneRoute)
                .OrderBy(f => f.PlannedDeparture)
                .ToListAsync();
        }
    }
}