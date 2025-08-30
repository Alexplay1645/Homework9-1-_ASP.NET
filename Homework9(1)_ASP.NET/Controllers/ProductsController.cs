using Microsoft.AspNetCore.Mvc;
using Classwork9_1_ASP.NET.Models;
using Classwork9_1_ASP.NET.Models;

namespace Classwork9_1_ASP.NET.Controllers
{
    public class ProductsController : Controller
    {
        public IActionResult Details(int rating = 0)
        {
            var product = new Product
            {
                Id = 1,
                Name = "iPhone 15 Pro Max 256GB",
                Price = 799,
                Rating = rating
            };

            return View(product);
        }
    }
}
