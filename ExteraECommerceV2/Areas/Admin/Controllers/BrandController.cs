using ExteraECommerceV2.Data;
using ExteraECommerceV2.Models;
using ExteraECommerceV2.Utilites;
using ExteraECommerceV2.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = ($"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE}"))]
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

            double TotalPage = Math.Ceiling(brands.Count() / 5.0);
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
        public IActionResult Create(CreateBrandWithLogo brandWithLogo)
        {
            Brand brand = new()
            {
               
                Name = brandWithLogo.Name,
                Status = brandWithLogo.Status
            };
            brand.CreateAt = DateTime.Now;
            if (brandWithLogo.logo is not null && brandWithLogo.logo.Length > 0)
            {
                //change  name this logo and registration his name 
              string fileNameWithoutExtension=  Path.GetFileNameWithoutExtension(brandWithLogo.logo.FileName);
                string fileName = $"{DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}_{fileNameWithoutExtension}_{Guid.NewGuid().ToString()}{Path.GetExtension(brandWithLogo.logo.FileName)}";
                brand.Logo = fileName;
                string filePath=Path.Combine(Directory.GetCurrentDirectory(),"wwwroot\\images\\brandlogos",fileName);
             
                    //if (System.IO.File.Exists(filePath)) { 
                    //  System.IO.File.Create(filePath);
                    //}
                using (var stream = System.IO.File.Create(filePath))
                {
                    brandWithLogo.logo.CopyTo(stream);
                }
               
            }
         
            db.Brands.Add(brand);
            db.SaveChanges();
            TempData["success-notifications"] = "Add Brand Successfly";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id, IFormFile logo)
        {
            var brands = db.Brands.FirstOrDefault(e => e.Id == id);
            if (brands is null)
            {
                return NotFound();
            }

            string OldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\brandlogos", brands.Logo);
            if (System.IO.File.Exists(OldFilePath))
                System.IO.File.Delete(OldFilePath);
            db.Brands.Remove(brands);
            db.SaveChanges();
            TempData["success-notifications"] = "delete Brand Successfly";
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
        public IActionResult Edit(UpdateBrandWithLogoVM updateBrandWithLogoVM)
        {
            Brand brand = new()
            {
                Id = updateBrandWithLogoVM.Id,
                Name = updateBrandWithLogoVM.Name,
                Status = updateBrandWithLogoVM.Status
            };
            var bransInDB = db.Brands.AsNoTracking().FirstOrDefault(e => e.Id == updateBrandWithLogoVM.Id);
            if(bransInDB is null) 
                return NotFound();
            if(updateBrandWithLogoVM.logo is not null)
            {
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(updateBrandWithLogoVM.logo.FileName);
                string fileName = $"{DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss")}_{fileNameWithoutExtension}_{Guid.NewGuid().ToString()}{Path.GetExtension(updateBrandWithLogoVM.logo.FileName)}";
                string OldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\brandlogos", bransInDB.Logo);
                if(System.IO.File.Exists(OldFilePath))
                    System.IO.File.Delete(OldFilePath);

                brand.Logo = fileName;
                string FilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\brandlogos", fileName);

                using (var stream = System.IO.File.Create(FilePath))
                {
                    updateBrandWithLogoVM.logo.CopyTo(stream);
                }
            }
            else
            {
                brand.Logo = bransInDB.Logo;
            }
             brand.UpdateAt = DateTime.Now;
           db.Brands.Update(brand);
            db.SaveChanges();
            TempData["success-notifications"] = "Edit Brand Successfly";
            return RedirectToAction(nameof(Index));
        }
    }
}
