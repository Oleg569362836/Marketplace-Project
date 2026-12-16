using DeliverySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers.Api
{
    [ApiController]
    [Route("api/delivery-methods")]
    public class DeliveryMethodsApiController : ControllerBase
    {
        private readonly IDeliveryRouterService _router;

        public DeliveryMethodsApiController(IDeliveryRouterService router)
        {
            _router = router;
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailable(
            [FromQuery] int settlementId,
            [FromQuery] bool isWinterSeason = false,
            [FromQuery] double windSpeedMs = 0,
            [FromQuery] double visibilityKm = 10)
        {
            try
            {
                var methods = await _router.GetAvailableMethodsAsync(settlementId, isWinterSeason, windSpeedMs, visibilityKm);
                return Ok(methods);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { error = ex.Message });
            }
        }
    }
}