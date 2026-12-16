using DeliverySystem.Data;
using DeliverySystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Controllers.Api
{
    [ApiController]
    [Route("api/drone-flights")]
    public class DroneFlightsApiController : ControllerBase
    {
        private readonly AppDbContext _db;

        public DroneFlightsApiController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var flights = await _db.DroneFlights
                .Include(f => f.DroneRoute)
                .Include(f => f.Operator)
                .OrderByDescending(f => f.PlannedDeparture)
                .ToListAsync();
            return Ok(flights);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DroneFlight flight)
        {
            if (flight == null) return BadRequest(new { error = "Пустое тело запроса" });
            if (string.IsNullOrWhiteSpace(flight.DroneId))
                return BadRequest(new { error = "Не указан DroneId" });
            if (flight.DroneRouteId <= 0)
                return BadRequest(new { error = "Не указан DroneRouteId" });

            flight.Status = string.IsNullOrWhiteSpace(flight.Status) ? "Ожидает" : flight.Status;
            if (flight.PlannedDeparture == null)
                flight.PlannedDeparture = DateTime.UtcNow.AddHours(1);

            _db.DroneFlights.Add(flight);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = flight.Id }, flight);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var flight = await _db.DroneFlights
                .Include(f => f.DroneRoute)
                .Include(f => f.Operator)
                .FirstOrDefaultAsync(f => f.Id == id);
            if (flight == null) return NotFound();
            return Ok(flight);
        }
    }
}