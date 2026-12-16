using DeliverySystem.Data;
using DeliverySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Controllers
{
    public class UavOperatorController : Controller
    {
        private readonly AppDbContext _db;

        public UavOperatorController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Routes = await _db.DroneRoutes.Include(r => r.DeliveryZone).ToListAsync();
            ViewBag.Flights = await _db.DroneFlights
                .Include(f => f.DroneRoute)
                .Include(f => f.Operator)
                .OrderByDescending(f => f.PlannedDeparture)
                .ToListAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(int droneRouteId, string droneId, DateTime? plannedDeparture)
        {
            if (droneRouteId > 0 && !string.IsNullOrWhiteSpace(droneId))
            {
                var flight = new DroneFlight
                {
                    DroneRouteId = droneRouteId,
                    DroneId = droneId,
                    Status = "Ожидает",
                    PlannedDeparture = plannedDeparture ?? DateTime.UtcNow.AddHours(1)
                };
                _db.DroneFlights.Add(flight);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Complete(int id)
        {
            var flight = await _db.DroneFlights.FindAsync(id);
            if (flight != null)
            {
                flight.Status = "Завершён";
                flight.ActualArrival = DateTime.UtcNow;
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}