using AppPruebaWeb1.Data;
using AppPruebaWeb1.Helpers;
using AppPruebaWeb1.Models;
using AppPruebaWeb1.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AppPruebaWeb1.Controllers
{
    public class ArticulosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ArticulosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Articulos
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index()
        {
            var articulos = await _context.Articulo
                                          .Include(a => a.Categoria)
                                          .Include(a=> a.Proveedor)
                                          .ToListAsync();
            return View(articulos);
        }

        public async Task<IActionResult> UserIndex()
        {
            // 1. Traer los artículos con sus categorías
            var articulos = await _context.Articulo
                .Include(a => a.Categoria)
                .AsNoTracking()
                .ToListAsync();

            // 2. Obtener el carrito del usuario desde la sesión
            var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito") ?? new List<ItemCarrito>();

            // 3. Restar del stock visual lo que ya está en el carrito
            foreach (var art in articulos)
            {
                var enCarrito = carrito.FirstOrDefault(c => c.ArticuloId == art.Id);
                if (enCarrito != null)
                {
                    art.Stock -= enCarrito.Cantidad;

                    // Para que no muestre stock negativo
                    if (art.Stock < 0)
                        art.Stock = 0;
                }
            }

            // 4. Devolver los artículos con stock ajustado
            return View(articulos);
        }


        // GET: Articulos/Create
        [Authorize(Roles = "Administrador")]
        public IActionResult Create()
        {
            var vm = new ArticuloVM
            {
                Articulo = new Articulo(),
                ListaCategorias = _context.Categoria.ToList(),
                ListaProveedores = _context.Proveedor.ToList()
            };
            return View(vm);
        }

        // POST: Articulos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Create(ArticuloVM vm)
        {
            if (ModelState.IsValid)
            {
                _context.Articulo.Add(vm.Articulo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Si hay error, recargamos la lista de categorías y proveedores
            vm.ListaCategorias = _context.Categoria.ToList();
            vm.ListaProveedores = _context.Proveedor.ToList();
            return View(vm);
        }

        // GET: Articulos/Edit/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var articulo = await _context.Articulo.FindAsync(id);
            if (articulo == null) return NotFound();

            var vm = new ArticuloVM
            {
                Articulo = articulo,
                ListaCategorias = _context.Categoria.ToList(),
                ListaProveedores = _context.Proveedor.ToList()
            };

            return View(vm);
        }

        // POST: Articulos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Edit(int id, ArticuloVM vm)
        {
            if (id != vm.Articulo.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(vm.Articulo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Articulo.Any(e => e.Id == vm.Articulo.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            vm.ListaCategorias = _context.Categoria.ToList();
            vm.ListaProveedores = _context.Proveedor.ToList();
            return View(vm);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var articulo = await _context.Articulo
                .Include(a => a.Categoria) // para que traiga el nombre de la categoría
                .Include(a=>a.Proveedor) //para que traiga el nombre del proveedor
                .FirstOrDefaultAsync(m => m.Id == id);

            if (articulo == null)
            {
                return NotFound();
            }

            return View(articulo);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPorCategoria(int categoriaId)
        {
            var articulos = await _context.Articulo
                .Where(a => a.CategoriaId == categoriaId)
                .Select(a => new {
                    id = a.Id,
                    nombre = a.Nombre,
                    precio = a.Precio
                })
                .ToListAsync();

            return Json(articulos);
        }


        // GET: Articulos/Delete/5
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var articulo = await _context.Articulo
                                         .Include(a => a.Categoria)
                                         .Include (a=>a.Proveedor)
                                         .FirstOrDefaultAsync(m => m.Id == id);
            if (articulo == null) return NotFound();

            return View(articulo);
        }

        // POST: Articulos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var articulo = await _context.Articulo.FindAsync(id);
            if (articulo != null)
            {
                _context.Articulo.Remove(articulo);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
