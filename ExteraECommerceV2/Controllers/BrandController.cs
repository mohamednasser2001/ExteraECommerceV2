using ExteraECommerceV2.Data;
using ExteraECommerceV2.Models;
using ExteraECommerceV2.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Controllers
{
    public class BrandController : Controller
    {
        private ApplicationDbContext db = new();
        public IActionResult Index(string BrandName, int page = 1)
        {
            var brands=db.Brands.AsNoTracking().AsQueryable();
            if (BrandName is not null)
            {
                brands = brands.Where(e => e.Name.ToLower().Contains(BrandName.Trim().ToLower()));
            }
            //if (Status)
            //{
            //    brands = brands.Where(e => e.Status);
            //}
            //else
            //{
            //    brands = brands.Where(e => !e.Status);
            //}

            double TotalPage = Math.Ceiling((brands.Count() / 6.0));
            int CurrantPage = page;
            BrandWithRelatedVM BrandWithRelatedVM = new()
            {
                Brands = brands.Skip((page - 1) * 5).Take(5).ToList(),
                TotalPage = TotalPage,
                CurrantPage = CurrantPage
            };
            return View(BrandWithRelatedVM);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Brand brand)
        {
            db.Brands.Add(brand);
            db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var brands = db.Brands.FirstOrDefault(e => e.Id == id);
            if (brands is null)
            {
                return NotFound();
            }
            db.Brands.Remove(brands);
            db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var brand=db.Brands.FirstOrDefault(b => b.Id == id);
            if (brand is null)
            {
                return NotFound();
            }
            return View(brand);
        }
        [HttpPost]
        public IActionResult Edit(Brand brand)
        {
           db.Brands.Update(brand);
            db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
