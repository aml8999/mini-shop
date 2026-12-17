
using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Laptop",
                Price = 25000,
                Category = "Electronics",
                Description = "High performance laptop suitable for work, study and daily use.",
                ImageUrl = "/images/laptop.jpg"
            },

            new Product
            {
                Id = 2,
                Name = "Mouse",
                Price = 500,
                Category = "Accessories",
                Description = "Comfortable wireless mouse with accurate tracking.",
                ImageUrl = "/images/mouse.jpg"
            },

            new Product
            {
                Id = 3,
                Name = "Keyboard",
                Price = 1000,
                Category = "Accessories",
                Description = "Mechanical keyboard designed for comfortable typing.",
                ImageUrl = "/images/keyboard.jpg"
            },

            new Product
            {
                Id = 4,
                Name = "Phone",
                Price = 15000,
                Category = "Electronics",
                Description = "Modern smartphone with a high quality display.",
                ImageUrl = "/images/phone.jpeg"
            },

            new Product
            {
                Id = 5,
                Name = "Headphones",
                Price = 2000,
                Category = "Audio",
                Description = "High quality headphones with clear sound.",
                ImageUrl = "/images/headphones.jpg"
            }
        };

        public IActionResult Index(string search, string category)
        {
            List<Product> filteredProducts = products;

            if (!string.IsNullOrEmpty(search))
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(category))
            {
                filteredProducts = filteredProducts
                    .Where(p => p.Category == category)
                    .ToList();
            }

            ViewBag.Categories = products
                .Select(p => p.Category)
                .Distinct()
                .ToList();

            return View(filteredProducts);
        }

        public IActionResult Details(int id)
        {
            Product? product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
