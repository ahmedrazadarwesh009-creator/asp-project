using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_web_app.Data;
using my_web_app.Models;

namespace my_web_app.Controllers
{
    public class DashboardController(AppDbContext _context) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveProduct(Product product)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Index");
            }

            if (product.ProductId == 0)
            {
                // New product
                _context.Products.Add(product);
            }
            else
            {
                // Existing product
                var existing = await _context.Products.FindAsync(product.ProductId);
                if (existing == null)
                {
                    return NotFound();
                }

                existing.ProductName = product.ProductName;
                existing.ProductDescription = product.ProductDescription;
                existing.ProductPrice = product.ProductPrice;
                existing.ProductVariation = product.ProductVariation;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index");
        }
    }
}