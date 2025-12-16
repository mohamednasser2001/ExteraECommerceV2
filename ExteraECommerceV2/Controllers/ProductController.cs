using ExteraECommerceV2.Data;
using ExteraECommerceV2.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Controllers
{
    public class ProductController : Controller
    {
        private ApplicationDbContext db = new();
        public IActionResult Index(string ProductName ,decimal? MinPrice,decimal? MaxPrice,int? CategryId,int? BrandId, int page=1)
        {
            var products=db.Products.AsNoTracking().Include(e=>e.Category).Include(e=>e.Brand).AsQueryable();
            if (ProductName is not null) { 
              products=products.Where(e=>e.Name.ToLower().Contains(ProductName.ToLower().Trim()));
            }
            if (MinPrice is not null)
            {
                products = products.Where(e=>e.Price > MinPrice);
            }

            if (MaxPrice is not null)
            {
                products = products.Where(e => e.Price < MaxPrice);
            }
            if (BrandId is not null) {
                products = products.Where(e => e.BrandId == BrandId);
            }
            if (CategryId is not null)
            {
                products = products.Where(e => e.CategoryId==CategryId);
            }
            var  categories=db.categories.AsNoTracking().AsQueryable();
            var brands = db.Brands.AsNoTracking().AsQueryable();
            double TotalPage = Math.Ceiling((brands.Count() / 6.0));
            ProductWithRelatedVM ProductWithRelatedVM = new()
            {
                Products=products.Skip((page-1)*5).Take(5).ToList(),
                Categories=categories.ToList(),
                Brands=brands.ToList(),
                CurrentPage=page,
                TotalPages=TotalPage
            };
            return View(ProductWithRelatedVM);
        }
    }
}
