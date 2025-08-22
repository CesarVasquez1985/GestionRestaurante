using System.Linq;
using Microsoft.AspNetCore.Mvc;
using GestionRestaurante.Models;

namespace GestionRestaurante.Controllers
{
    public class MenusController : Controller
    {
        private readonly RestauranteContext _context;
        public MenusController(RestauranteContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var menus = _context.Menus.ToList();
            return View(menus);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var menu = _context.Menus.FirstOrDefault(m => m.MenuId == id);
            if (menu == null) return NotFound();
            return View(menu);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Menu menu)
        {
            if (ModelState.IsValid)
            {
                _context.Menus.Add(menu);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(menu);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var menu = _context.Menus.Find(id);
            if (menu == null) return NotFound();
            return View(menu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Menu menu)
        {
            if (id != menu.MenuId) return NotFound();
            if (ModelState.IsValid)
            {
                _context.Update(menu);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(menu);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var menu = _context.Menus.FirstOrDefault(m => m.MenuId == id);
            if (menu == null) return NotFound();
            return View(menu);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var menu = _context.Menus.Find(id);
            if (menu != null)
            {
                _context.Menus.Remove(menu);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
