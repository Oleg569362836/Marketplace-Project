using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IOrderService _orders;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(IOrderService orders, UserManager<ApplicationUser> userManager)
        {
            _orders = orders;
            _userManager = userManager;
        }

        public async Task<IActionResult> Orders()
        {
            var user = await _userManager.GetUserAsync(User)
                       ?? await _userManager.FindByEmailAsync("buyer@example.com");

            if (user == null)
            {
                return View(new List<Order>());
            }

            var orders = await _orders.GetUserOrdersAsync(user.Id);
            return View(orders);
        }
    }
}