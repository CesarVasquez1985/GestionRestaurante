using System.Linq;
using Microsoft.AspNetCore.Mvc;
using GestionRestaurante.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionRestaurante.Controllers
{
    public class OrdenesController : Controller
    {
        private readonly RestauranteContext _context;
        public OrdenesController(RestauranteContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var ordenes = _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.OrdenesMenus)
                    .ThenInclude(om => om.Menu)
                .ToList();
            return View(ordenes);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var orden = _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.OrdenesMenus!)
                    .ThenInclude(om => om.Menu)
                .FirstOrDefault(o => o.OrdenId == id);
            if (orden == null) return NotFound();
            return View(orden);
        }

        public IActionResult Create()
        {
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Menus = _context.Menus.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(int ClienteId, int[] MenuIds, int[] Cantidades)
        {
            if (MenuIds.Length != Cantidades.Length || MenuIds.Length == 0)
            {
                ModelState.AddModelError("", "Debe seleccionar al menos un menú y cantidad.");
            }
            if (ModelState.IsValid)
            {
                var orden = new Orden { ClienteId = ClienteId, Fecha = System.DateTime.Now };
                _context.Ordenes.Add(orden);
                _context.SaveChanges();
                for (int i = 0; i < MenuIds.Length; i++)
                {
                    _context.OrdenesMenus.Add(new OrdenMenu { OrdenId = orden.OrdenId, MenuId = MenuIds[i], Cantidad = Cantidades[i] });
                }
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Menus = _context.Menus.ToList();
            return View();
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return NotFound();
            var orden = _context.Ordenes
                .Include(o => o.OrdenesMenus)
                .FirstOrDefault(o => o.OrdenId == id);
            if (orden == null) return NotFound();
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Menus = _context.Menus.ToList();
            return View(orden);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, int ClienteId, int[] MenuIds, int[] Cantidades)
        {
            var orden = _context.Ordenes.Include(o => o.OrdenesMenus).FirstOrDefault(o => o.OrdenId == id);
            if (orden == null) return NotFound();
            if (MenuIds.Length != Cantidades.Length || MenuIds.Length == 0)
            {
                ModelState.AddModelError("", "Debe seleccionar al menos un menú y cantidad.");
            }
            if (ModelState.IsValid)
            {
                orden.ClienteId = ClienteId;
                // Eliminar menús anteriores
                if (orden.OrdenesMenus != null)
                    _context.OrdenesMenus.RemoveRange(orden.OrdenesMenus);
                // Agregar nuevos menús
                for (int i = 0; i < MenuIds.Length; i++)
                {
                    _context.OrdenesMenus.Add(new OrdenMenu { OrdenId = orden.OrdenId, MenuId = MenuIds[i], Cantidad = Cantidades[i] });
                }
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clientes = _context.Clientes.ToList();
            ViewBag.Menus = _context.Menus.ToList();
            return View(orden);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var orden = _context.Ordenes
                .Include(o => o.Cliente)
                .Include(o => o.OrdenesMenus!)
                    .ThenInclude(om => om.Menu)
                .FirstOrDefault(o => o.OrdenId == id);
            if (orden == null) return NotFound();
            return View(orden);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var orden = _context.Ordenes.Include(o => o.OrdenesMenus).FirstOrDefault(o => o.OrdenId == id);
            if (orden != null)
            {
                if (orden.OrdenesMenus != null)
                    _context.OrdenesMenus.RemoveRange(orden.OrdenesMenus);
                _context.Ordenes.Remove(orden);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
