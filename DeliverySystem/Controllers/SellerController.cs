using DeliverySystem.Models;
using DeliverySystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace DeliverySystem.Controllers
{
    public class SellerController : Controller
    {
        private readonly IProductService _products;

        public SellerController(IProductService products)
        {
            _products = products;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _products.GetAllAsync();
            return View(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                await _products.CreateAsync(product);
                return RedirectToAction(nameof(Index));
            }
            return View("Index", await _products.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _products.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}