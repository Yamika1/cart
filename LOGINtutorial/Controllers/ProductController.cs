using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace LOGINtutorial.Controllers
{
    public class ProductController : Controller
    {
        private readonly InMemoryCatalog catalog;

        public ProductController(InMemoryCatalog catalog)
        {
            this.catalog = catalog;
        }  
        public IActionResult Index() => View(catalog.Products);

        [HttpGet]
        public IActionResult AddToCart(int id)
        {
            var product = catalog.Find(id);
            if (product == null) return NotFound();

            return View(product);
        }
     
        [HttpPost]
        public IActionResult AddToCart(int id, int qty = 1)
        {
            var product = catalog.Find(id);
            if (product == null) return NotFound();


            var data = HttpContext.Session.GetString("CART");
            var cart = data == null ? new List<CartItem>() : JsonSerializer.Deserialize<List<CartItem>>(data) ?? new List<CartItem>();

            
           
            var existing = cart.FirstOrDefault(c => c.ProductId == id);
            if (existing == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    UnitPrice = product.Price,
                    Quantity = Math.Max(1, qty)
                });
            }
            else
            {
                var updated = existing with { Quantity = existing.Quantity + Math.Max(1, qty) };
                cart.Remove(existing);
                cart.Add(updated);
            }

           
            var json = JsonSerializer.Serialize(cart.OrderBy(c => c.ProductId).ToList());
            HttpContext.Session.SetString("CART", json);

            TempData["msg"] = $"{product.Name} added to cart";

            return RedirectToAction("Index", "Cart");
        }
    }
}