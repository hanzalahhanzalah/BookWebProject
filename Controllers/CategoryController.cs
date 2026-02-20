using BookWebFinal.Data;
using BookWebFinal.Models;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookWebFinal.Controllers
{
    public class CategoryController : Controller
    {
        private readonly ApplicationDbContext _db;
        public CategoryController(ApplicationDbContext db)

        {
            _db = db;

        }
        public async  Task<IActionResult> Index(string? search, int page=1)

        {

            var query = _db.Categories.AsQueryable();
            if (!string.IsNullOrEmpty(search))

            {
                //query = query.Where(c => c.Name.Contains(search.ToLower()));

                query = query.Where(c =>  EF.Functions.Like(c.Name, $"%{search}%"));

            }
            int pageSize = 5;
            int totalRecords = await query.CountAsync();
            int skip = (page - 1) * pageSize;

            //var objCategoryList = await _db.Categories.ToListAsync();
            var objCategoryList = await query
                                   .OrderBy(c => c.Id) // NEVER skip this
                                   .Skip(skip)
                                   .Take(pageSize)
                                   .AsNoTracking()
                                   .ToListAsync();
            int totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);


            return View(objCategoryList);
        }
        //get
        public IActionResult Create()
        {
            return View();
        }
        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category obj)
        {
            if (obj.Name == obj.Order.ToString()) {
                ModelState.AddModelError("Custom", "Name and Order can not be same");

            }

            
            if (ModelState.IsValid)
            {
               await _db.Categories.AddAsync(obj);
               await _db.SaveChangesAsync();
                TempData["success"] = "Category created success fully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        //get
        public async Task<IActionResult> Edit(int id)

        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var CategoriesFromDb = await _db.Categories.FindAsync(id);

            //var CategoriesFromDbFirst = _db.Categories.FirstOrDefault(c => c.Id == id);
            //var CategoriesFromDbSingle = _db.Categories.SingleOrDefault(c => c.Id == id);
            if (CategoriesFromDb == null) {
                return NotFound();
            }  

            return View(CategoriesFromDb);
        }
        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category obj)
        {
            if (obj.Name == obj.Order.ToString())
            {
                ModelState.AddModelError("Name", "Name and Order cannot be same");


            }


            if (ModelState.IsValid)
            {
                 _db.Categories.Update(obj);
               await  _db.SaveChangesAsync();
                TempData["success"] = "Category updated success fully";
                return RedirectToAction("Index");
            }
            return View(obj);
        }
        //get
        public IActionResult Delete(int? id)

        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var CategoriesFromDb = _db.Categories.Find(id);

            //var CategoriesFromDbFirst = _db.Categories.FirstOrDefault(c => c.Id == id);
            //var CategoriesFromDbSingle = _db.Categories.SingleOrDefault(c => c.Id == id);
            if (CategoriesFromDb == null)
            {
                return NotFound();
            }

            return View(CategoriesFromDb);
        }
        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePost(int id)
        {
            var obj= await _db.Categories.FindAsync(id);
            if (obj == null) 
                return NotFound();
                _db.Categories.Remove(obj);
               await _db.SaveChangesAsync();
            TempData["success"] = "Category deleted success fully";
            return RedirectToAction("Index");
            
            
        }

    }
}
