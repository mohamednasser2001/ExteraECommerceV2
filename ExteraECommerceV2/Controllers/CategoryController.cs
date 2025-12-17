using ExteraECommerceV2.Data;
using ExteraECommerceV2.Models;
using ExteraECommerceV2.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExteraECommerceV2.Controllers
{
     
    
    public class CategoryController : Controller
    {
        private ApplicationDbContext db = new();
        public IActionResult Index(string CategoryName,int page=1)
        {
            var categories = db.categories.AsNoTracking().AsQueryable();
            if(CategoryName is not null)
            {
                categories = categories.Where(e => e.Name.ToLower().Contains(CategoryName.Trim().ToLower()));
            }
            //if (Status)
            //{
            //    categories = categories.Where(e => e.Status);
            //}
            //else
            //{
            //    categories = categories.Where(e => !e.Status);
            //}
          //  categories = Status ? categories.Where(e => e.Status) : categories.Where(e => !e.Status);
           double TotalPage=Math.Ceiling((categories.Count()/6.0));
            int CurrantPage = page;
            CategoryWithRelatedVM CategoryWithRelatedVM = new()
            {
                Categories=categories.Skip((page-1)*5).Take(5).ToList(),
                TotalPage=TotalPage,
                CurrantPage=CurrantPage

            };
                return View(CategoryWithRelatedVM);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
            category.CreateAt = DateTime.Now;
            db.categories.Add(category);
            db.SaveChanges();
            TempData["success-notifications"] = "Add Category Successfly";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var category=db.categories.FirstOrDefault(e => e.Id==id);
            if (category is null)
            {
               return NotFound();
            }
            db.categories.Remove(category);
            db.SaveChanges();
            TempData["success-notifications"] = "delete Category Successfly";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var category=db.categories.FirstOrDefault(e=>e.Id==id);
            if (category is null)
            {
                return NotFound();
            }

            return View(category);
        }

        [HttpPost]
        public ActionResult Edit(Category category)
        {
            category.UpdateAt = DateTime.Now;
            db.categories.Update(category);
            db.SaveChanges();
            TempData["success-notifications"] = "Edit Category Successfly";
            return   RedirectToAction(nameof(Index));
        }
    }
}
