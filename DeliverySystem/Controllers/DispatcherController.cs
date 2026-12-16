using DeliverySystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DeliverySystem.Controllers
{
    public class DispatcherController : Controller
    {
        private readonly AppDbContext _db;

        public DispatcherController(AppDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Zones = await _db.DeliveryZones.ToListAsync();
            ViewBag.Routes = await _db.GroundRoutes.Include(r => r.DeliveryZone).ToListAsync();
            ViewBag.WinterRoads = await _db.WinterRoads.Include(w => w.DeliveryZone).ToListAsync();
            ViewBag.Weather = await _db.WeatherConditions.Include(w => w.DeliveryZone).OrderByDescending(w => w.RecordedAt).ToListAsync();
            var orders = await _db.Orders
                .Include(o => o.DeliveryMethod)
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .Take(20)
                .ToListAsync();
            return View(orders);
        }
    }
}