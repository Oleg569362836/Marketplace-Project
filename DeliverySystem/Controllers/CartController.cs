using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class CartController : Controller
    {
        private readonly ICartService _cart;
        private readonly IProductService _products;
        private readonly IDeliveryRouterService _router;
        private readonly IOrderService _orders;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartController(
            ICartService cart,
            IProductService products,
            IDeliveryRouterService router,
            IOrderService orders,
            UserManager<ApplicationUser> userManager)
        {
            _cart = cart;
            _products = products;
            _router = router;
            _orders = orders;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var items = _cart.GetItems();
            var productList = new List<(Product Product, int Quantity)>();

            foreach (var item in items)
            {
                var p = await _products.GetByIdAsync(item.ProductId);
                if (p != null) productList.Add((p, item.Quantity));
            }

            ViewBag.DeliveryOptions = await _router.GetAvailableMethodsAsync(1, isWinterSeason: true, windSpeedMs: 5, visibilityKm: 10);
            return View(productList);
        }

        public IActionResult Add(int id)
        {
            _cart.Add(id);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Update(int productId, int quantity)
        {
            _cart.Update(productId, quantity);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            _cart.Remove(productId);
            return RedirectToAction(nameof(Index));
        }

        // AJAX-эндпоинты
        [HttpPost]
        public IActionResult AddAjax(int id)
        {
            _cart.Add(id);
            return Ok();
        }

        [HttpPost]
        public IActionResult RemoveAjax(int productId)
        {
            _cart.Remove(productId);
            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateAjax(int productId, int quantity)
        {
            _cart.Update(productId, quantity);
            return Ok();
        }

        [HttpGet]
        public IActionResult Count()
        {
            var count = _cart.GetItems().Sum(i => i.Quantity);
            return Content(count.ToString());
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(int deliveryMethodId, int deliveryZoneId)
        {
            var items = _cart.GetItems();
            if (!items.Any())
                return RedirectToAction(nameof(Index));

            var user = await _userManager.GetUserAsync(User)
                       ?? await _userManager.FindByEmailAsync("buyer@example.com");

            if (user == null)
            {
                TempData["Error"] = "Не найден пользователь для оформления заказа. Запустите SeedData.";
                return RedirectToAction(nameof(Index));
            }

            var request = new OrderRequest
            {
                UserId = user.Id,
                DeliveryMethodId = deliveryMethodId,
                DeliveryZoneId = deliveryZoneId,
                Items = items.Select(i => new OrderItemRequest { ProductId = i.ProductId, Quantity = i.Quantity }).ToList()
            };

            try
            {
                await _orders.CreateOrderAsync(request);
                _cart.Clear();
                return RedirectToAction("Orders", "Account");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.InnerException != null
                    ? $"{ex.Message} | Inner: {ex.InnerException.Message}"
                    : ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}