using System.Diagnostics;
using ExteraECommerceV2.Data;
using ExteraECommerceV2.Models;
using ExteraECommerceV2.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Areas.Customer.Controllers
{
	[Area("Customer")]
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

            var TotalPages = Math.Ceiling(products.Count() / 8.0);
            products = products.Skip((page - 1) * 8).Take(8);

            var categories=db.categories.Include(e=>e.Products).AsNoTracking().AsQueryable();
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
        public IActionResult Details(int id) 
        {    
          
            var product=db.Products.FirstOrDefault(e=>e.Id == id);
            if (product is null)
            {
                return NotFound();
            }
            product.Traffic += 1;
            db.SaveChanges();
            var productInSameCategory = db.Products.Include(e => e.Category).Where
                (e => e.CategoryId == product.CategoryId && e.Id != product.Id)
                .Skip(0).Take(4);
            var ProductInSameName = db.Products.Include(e => e.Category).
                Where(e => e.Name.ToLower().Contains(product.Name) && e.Id != product.Id);

            var ProductInSamePrice = db.Products.Include(e => e.Category).Where(e => (e.Price >
             product.Price - (product.Price * (0.1m))) && (e.Price < product.Price + (product.Price * (0.1m))) && e.Id != product.Id);

            var TopProducts = db.Products.Include(e => e.Category).Where(e => e.Id != product.Id).
                OrderByDescending(e => e.Traffic).Skip(0).Take(4);

            var ProductInSameBrand = db.Products.Include(e => e.Brand).
                Where(e => e.BrandId == product.BrandId && e.Id != product.Id);
            ProductDetailsVM ProductDetailsVM = new()
            {
                Product = product,
                productInSameCategory = productInSameCategory.ToList(),
                ProductInSameName= ProductInSameName.ToList(),
                ProductInSamePrice= ProductInSamePrice.ToList(),
                TopProducts = TopProducts.ToList(),
                ProductInSameBrand= ProductInSameBrand.ToList(),

            };
                return View(ProductDetailsVM);
        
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
