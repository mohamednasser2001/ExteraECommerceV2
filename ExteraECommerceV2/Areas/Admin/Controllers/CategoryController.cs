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
    [Authorize(Roles =($"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE},{SD.EMPLOYEE}"))]
    public class CategoryController : Controller
    {
        private ApplicationDbContext db = new();
        public IActionResult Index(FilterVM filterVM)
        {
            var categories = db.categories.AsNoTracking().AsQueryable();
            if(filterVM.Name is not null)
            {
                categories = categories.Where(e => e.Name.ToLower().Contains(filterVM.Name.Trim().ToLower()));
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
           double TotalPage=Math.Ceiling(categories.Count()/5.0);
            int CurrantPage = filterVM.Page;
            CategoryWithRelatedVM CategoryWithRelatedVM = new()
            {
                Categories=categories.Skip((filterVM.Page - 1)*5).Take(5).ToList(),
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
        [Authorize(Roles = ($"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}"))]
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
        [Authorize(Roles = ($"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}"))]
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
        [Authorize(Roles = ($"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}"))]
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
