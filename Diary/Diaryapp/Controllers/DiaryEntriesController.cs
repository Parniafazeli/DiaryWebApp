using Diaryapp.Data;
using Diaryapp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Diaryapp.Controllers
{
    public class DiaryEntriesController : Controller
    {
        private readonly ApplicationDbContext Db;

        public DiaryEntriesController(ApplicationDbContext db)
        {
            Db = db;
        }

        public IActionResult Index()
        {
            List<Diary> entries=Db.Diaries.ToList();
            return View(entries);
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if(id==null || id == 0)
            {
                return NotFound();
            }
            Diary? diary = Db.Diaries.Find(id);
            if (diary == null) {
                return NotFound();
             }
            return View(diary);
        }

        [HttpPost]
        public IActionResult Edit(Diary obj)
        {
            if (obj == null && obj.Title.Length < 4)
            {
                ModelState.AddModelError("Title", "Title is too short.");
            }

            if (ModelState.IsValid)
            {
                Db.Diaries.Update(obj);
                Db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        
        public IActionResult Creat()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Creat(Diary obj)
        {
            if (obj == null && obj.Title.Length < 4) {
                ModelState.AddModelError("Title", "Title is too short.");
            }

            if (ModelState.IsValid)
            {
                Db.Diaries.Add(obj);
                Db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        [HttpGet]
        public IActionResult Delete(int? id) {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            Diary? diary = Db.Diaries.Find(id);
            if (diary == null)
            {
                return NotFound();
            }
            return View(diary);
        }
        [HttpPost]
        public IActionResult Delete(Diary obj)
        {

            Db.Diaries.Remove(obj);
            Db.SaveChanges();
            return RedirectToAction("Index");
        }      
    }
}
