using ExteraECommerceV2.Data;
using ExteraECommerceV2.Models;
using ExteraECommerceV2.Utilites;
using ExteraECommerceV2.ViewModels;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = ($"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE}"))]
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
            double TotalPage = Math.Ceiling(products.Count() / 5.0);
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
        [HttpGet]
        public IActionResult Create()
        {
            var categories = db.categories.AsNoTracking().AsQueryable();
            var brands = db.Brands.AsNoTracking().AsQueryable();
            ProductVM ProductVM = new()
            {
                Categories = categories.ToList(),
                Brands = brands.ToList()
            };

            return View(ProductVM);
        }
        [HttpPost]
        public IActionResult Create(CreatProductVM CreatProductVM)
        {
            Product product = CreatProductVM.Adapt<Product>();

            #region Main Image
            if (CreatProductVM.MainImg != null && CreatProductVM.MainImg.Length > 0)
            {
                var fileName =
                    $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_" +
                    $"{Path.GetFileNameWithoutExtension(CreatProductVM.MainImg.FileName)}_" +
                    $"{Guid.NewGuid()}" +
                    $"{Path.GetExtension(CreatProductVM.MainImg.FileName)}";

                var filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot/images/productImages",
                    fileName
                );

                using (var stream = System.IO.File.Create(filePath))
                {
                    CreatProductVM.MainImg.CopyTo(stream);
                }

                product.MainImg = fileName;
            }
            #endregion

            // ✅ 1️⃣ احفظ المنتج الأول
            db.Products.Add(product);
            db.SaveChanges(); // ⬅️ هنا الـ ID بيتولد

            #region Sub Images
            if (CreatProductVM.SubImages != null && CreatProductVM.SubImages.Count > 0)
            {
                foreach (var item in CreatProductVM.SubImages)
                {
                    var fileName =
                        $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_" +
                        $"{Path.GetFileNameWithoutExtension(item.FileName)}_" +
                        $"{Guid.NewGuid()}" +
                        $"{Path.GetExtension(item.FileName)}";

                    var filePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images/productImages/productSubImages",
                        fileName
                    );

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        item.CopyTo(stream);
                    }

                    db.ProductSubImgs.Add(new ProductSubImg
                    {
                        SubImg = fileName,
                        ProductId = product.Id // ✅ دلوقتي صح
                    });
                }

                db.SaveChanges();
            }
            #endregion

            #region Colors
            if (CreatProductVM.Colors != null && CreatProductVM.Colors.Count > 0)
            {
                foreach (var item in CreatProductVM.Colors)
                {
                    db.ProductColors.Add(new ProductColor
                    {
                        Color = item,
                        ProductId = product.Id // ✅
                    });
                }

                db.SaveChanges();
            }
            #endregion

            return RedirectToAction(nameof(Index));
        }




        [HttpGet]
        public IActionResult Edit(int id)
        {
            var product=db.Products.FirstOrDefault(e => e.Id == id);
            if (product is null) { 
              return NotFound();
            }
            var categories = db.categories.AsNoTracking().AsQueryable();
            var brands = db.Brands.AsNoTracking().AsQueryable();
            var ProductSubImages=db.ProductSubImgs.Where(e=>e.ProductId==id);
            var ProductColors = db.ProductColors.Where(e => e.ProductId == id);

            ProductVM productVM = new()
            {
                Product=product,
                Brands=brands.ToList(),
                Categories=categories.ToList(),
                ProductSubImages = ProductSubImages.ToList(),
                ProductColors=ProductColors.ToList(),
            };
            return View(productVM);
        }
        [HttpPost]
        public IActionResult Edit(UpdateProductVM updateProductVM)
        {
            var ProductInDb=db.Products.FirstOrDefault(e=>e.Id==updateProductVM.Id);
            if(ProductInDb is null)
            {
                return NotFound();
            }
            //update mainimag is exist
            #region  //update mainimag is exist
            if (updateProductVM.MainImg != null)
            {
                if(updateProductVM.MainImg.Length>0)
                {
                    //remove from wwwroot
                    var oldFilePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images/productImages", ProductInDb.MainImg);
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }

                    //new 
                    var fileName =
                        $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_" +
                        $"{Path.GetFileNameWithoutExtension(updateProductVM.MainImg.FileName)}_" +
                        $"{Guid.NewGuid()}" +
                        $"{Path.GetExtension(updateProductVM.MainImg.FileName)}";

                    var filePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot/images/productImages",
                        fileName
                    );
             

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        updateProductVM.MainImg.CopyTo(stream);
                    }
                  

                    ProductInDb.MainImg = fileName;
                }
            }
            #endregion


            #region update subimages is exist
            if(updateProductVM.SubImages != null)
            {
                
                if (updateProductVM.SubImages.Count > 0)
                {
                    //delete old subimg
                    var oldSubImg = db.ProductSubImgs.Where(e => e.ProductId == updateProductVM.Id);
                    foreach (var item in oldSubImg)
                    {
                        var oldFilePath = Path.Combine(
                     Directory.GetCurrentDirectory(),
                     "wwwroot/images/productImages/productSubImages", item.SubImg);

                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                        db.ProductSubImgs.Remove(item);

                    }

               
                    //add new subimages
                    foreach (var item in updateProductVM.SubImages)
                    {
                        var fileName =
                            $"{DateTime.Now:yyyy-MM-dd_HH-mm-ss}_" +
                            $"{Path.GetFileNameWithoutExtension(item.FileName)}_" +
                            $"{Guid.NewGuid()}" +
                            $"{Path.GetExtension(item.FileName)}";

                        var filePath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot/images/productImages/productSubImages",
                            fileName
                        );

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            item.CopyTo(stream);
                        }

                        

                        db.ProductSubImgs.Add(new ProductSubImg
                        {
                            SubImg = fileName,
                            ProductId =updateProductVM.Id 
                        });
                       
                    }
                 
                }
              
            }
            #endregion
            #region update colors is exist
            if(updateProductVM.Colors  != null)
            {
                if (updateProductVM.Colors.Count > 0)
                {
                    var oldColors=db.ProductColors.Where(e=>e.ProductId==updateProductVM.Id);
                    db.ProductColors.RemoveRange(oldColors);

                    foreach(var item in updateProductVM.Colors)
                    {
                        db.ProductColors.Add(new()
                        {
                            Color = item,
                            ProductId=updateProductVM.Id
                        });
                    }
                }
            }
            #endregion

            ProductInDb.Name= updateProductVM.Name;
            ProductInDb.Description= updateProductVM.Description;
            ProductInDb.Status= updateProductVM.Status;
            ProductInDb.Quantity= updateProductVM.Quantity;
            ProductInDb.Price= updateProductVM.Price;
            ProductInDb.Discount= updateProductVM.Discount;
            ProductInDb.CategoryId=updateProductVM.CategoryId;
            ProductInDb.BrandId=updateProductVM.BrandId;
            db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var product = db.Products.FirstOrDefault(x => x.Id == id);
            if (product is null)
            {
                return NotFound();
            }
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\productImages", product.MainImg);
            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            var oldProductSubImages = db.ProductSubImgs.Where(e => e.ProductId == id);
            foreach (var item in oldProductSubImages)
            {
                var oldSubImages = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\productImages\\productSubImages", item.SubImg);
                if (System.IO.File.Exists(oldSubImages))
                {
                    System.IO.File.Delete(oldSubImages);
                }
            }
            db.Products.Remove(product);
            db.SaveChanges();


            return RedirectToAction(nameof(Index));
        }

        public IActionResult DeleteSubImg(string subImg ,int ProductId)
        {
            var productSubImg = db.ProductSubImgs.FirstOrDefault(e => e.SubImg == subImg && e.ProductId == ProductId);
            if(productSubImg is null)
            {
                return NotFound();
            }
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\productImages\\productSubImages",productSubImg.SubImg);
            if (System.IO.File.Exists(oldFilePath))
            {
                System.IO.File.Delete(oldFilePath);
            }
            db.ProductSubImgs.Remove(productSubImg);
            db.SaveChanges();
            return RedirectToAction(nameof(Edit), new {id=ProductId});
        }

        public IActionResult DeleteColor(int id)
        {
            var productColor = db.ProductColors.FirstOrDefault(e => e.Id==id);
            if (productColor is null)
            {
                return NotFound();
            }
     
            db.ProductColors.Remove(productColor);
            db.SaveChanges();
            return RedirectToAction(nameof(Edit), new { id = productColor.ProductId });
        }
    }
}
