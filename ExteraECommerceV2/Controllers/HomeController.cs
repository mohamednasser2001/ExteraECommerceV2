using System.Diagnostics;
using ExteraECommerceV2.Data;
using ExteraECommerceV2.Models;
using ExteraECommerceV2.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplicationDbContext db = new();

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(string ProductName,decimal? MinPrice,decimal? MaxPrice,int? CategryId,int? BrandId,bool isHot,int page=1)
        {
            var products=db.Products.AsNoTracking().Include(c=>c.Category).AsQueryable();

            if (ProductName is not null) { 
             products=products.Where(e=>e.Name.Contains(ProductName));
            }

            if (MinPrice is not null) {
                products = products.Where(e => e.Price > MinPrice);
            
            }


            if (MaxPrice is not null)
            {
                products = products.Where(e => e.Price<MaxPrice);

            }


            if (CategryId is not null) {
                products = products.Where(e => e.CategoryId == CategryId);
            }
            if (BrandId is not null) { 
                products=products.Where(e=>e.BrandId == BrandId);
            }
            if (isHot)
            {
                products = products.Where(e => e.Discount>10);
            }

            var TotalPages = Math.Ceiling(products.Count() / 6.0);
            products = products.Skip((page - 1) * 6).Take(6);

            var categories=db.categories.AsNoTracking().AsQueryable();
            var brands = db.Brands.AsNoTracking().AsQueryable();
            ProductWithRelatedVM ProductWithRelatedVM = new()
            {
                Products = products.ToList(),
                Categories=categories.ToList(),
                Brands=brands.ToList(),
                TotalPages=TotalPages,
                 CurrentPage=page
            }; 
            return View(ProductWithRelatedVM);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
