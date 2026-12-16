using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class ShopController : Controller
    {
        private readonly IProductService _productService;
        private readonly IDeliveryRouterService _deliveryRouter;

        public ShopController(IProductService productService, IDeliveryRouterService deliveryRouter)
        {
            _productService = productService;
            _deliveryRouter = deliveryRouter;
        }

        // Главная — витрина с категориями и популярными товарами
        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            var categories = new[] { "Продукты", "Одежда", "Техника", "Аптеки", "Для дома", "Туризм" };
            ViewBag.Categories = categories;
            return View(products);
        }

        // Каталог с фильтрами/поиском/сортировкой
        public async Task<IActionResult> Catalog(string? search, decimal? minPrice, decimal? maxPrice, string? sort)
        {
            var products = await _productService.GetAllAsync(search, minPrice, maxPrice);

            products = sort switch
            {
                "price_asc" => products.OrderBy(p => p.Price).ToList(),
                "price_desc" => products.OrderByDescending(p => p.Price).ToList(),
                "name" => products.OrderBy(p => p.Name).ToList(),
                _ => products
            };

            ViewBag.Search = search;
            ViewBag.MinPrice = minPrice;
            ViewBag.MaxPrice = maxPrice;
            ViewBag.Sort = sort;

            return View(products);
        }

        // Страница товара + доступные способы доставки
        public async Task<IActionResult> Product(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null) return NotFound();

            // Доступные способы доставки для зоны по умолчанию (Id=1)
            var deliveryMethods = await _deliveryRouter.GetAvailableMethodsAsync(1, isWinterSeason: true, windSpeedMs: 5, visibilityKm: 10);
            ViewBag.DeliveryMethods = deliveryMethods;

            return View(product);
        }
    }
}