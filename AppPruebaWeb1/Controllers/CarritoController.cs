using AppPruebaWeb1.Data;
using AppPruebaWeb1.Helpers;
using AppPruebaWeb1.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AppPruebaWeb1.Controllers
{
    public class CarritoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CarritoController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Ver Carrito
        public IActionResult Index()
        {
            var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito") ?? new List<ItemCarrito>();
            return View(carrito);
        }

        [HttpPost]
        public IActionResult Agregar([FromBody] CarritoDto dto)
        {
            int articuloId = dto.ArticuloId;

            var articulo = _context.Articulo.FirstOrDefault(a => a.Id == articuloId);
            if (articulo == null) return NotFound();

            var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito") ?? new List<ItemCarrito>();
            var existente = carrito.FirstOrDefault(i => i.ArticuloId == articuloId);

            int cantidadActual = existente?.Cantidad ?? 0;
            int stockDisponible = articulo.Stock - cantidadActual;

            if (stockDisponible <= 0)
            {
                return BadRequest($"No hay más stock disponible para {articulo.Nombre}.");
            }

            if (existente != null)
            {
                existente.Cantidad++;
            }
            else
            {
                carrito.Add(new ItemCarrito
                {
                    ArticuloId = articulo.Id,
                    Nombre = articulo.Nombre,
                    PrecioUnitario = articulo.Precio,
                    Cantidad = 1
                });
            }

            HttpContext.Session.SetObjectAsJson("Carrito", carrito);
            return Ok();
        }



        // Eliminar del carrito
        [HttpPost]
        public IActionResult EliminarDelCarrito(int articuloId)
        {
            var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito") ?? new List<ItemCarrito>();

            var item = carrito.FirstOrDefault(d => d.ArticuloId == articuloId);
            if (item != null)
            {
                carrito.Remove(item);
                HttpContext.Session.SetObjectAsJson("Carrito", carrito);
            }

            return RedirectToAction("Index");
        }


        // Confirmar compra (requiere login)
        [HttpPost]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> FinalizarCompra()
        {
            // 1. Recuperar carrito de sesión
            var carrito = HttpContext.Session.GetObjectFromJson<List<ItemCarrito>>("Carrito");
            if (carrito == null || !carrito.Any())
            {
                TempData["Error"] = "El carrito está vacío.";
                return RedirectToAction("UserIndex", "Articulos");
            }

            // 2. Obtener usuario actual
            var userId = _userManager.GetUserId(User);

            // 3. Validar stock antes de guardar venta
            foreach (var item in carrito)
            {
                var articulo = await _context.Articulo.FindAsync(item.ArticuloId);
                if (articulo == null)
                {
                    TempData["Error"] = $"El artículo con ID {item.ArticuloId} no existe.";
                    return RedirectToAction("UserIndex", "Articulos");
                }

                if (articulo.Stock < item.Cantidad)
                {
                    TempData["Error"] = $"No hay stock suficiente de {articulo.Nombre}. Stock disponible: {articulo.Stock}";
                    return RedirectToAction("UserIndex", "Articulos");
                }
            }

            // 4. Crear la venta
            var venta = new Venta
            {
                UsuarioId = userId,
                Fecha = DateTime.Now,
                Total = carrito.Sum(c => c.Cantidad * c.PrecioUnitario),
                DetallesVenta = new List<DetalleVenta>()
            };

            // 5. Agregar detalles y descontar stock
            foreach (var item in carrito)
            {
                var articulo = await _context.Articulo.FindAsync(item.ArticuloId);

                // descontar stock
                articulo.Stock -= item.Cantidad;
                _context.Articulo.Update(articulo);

                // agregar detalle
                venta.DetallesVenta.Add(new DetalleVenta
                {
                    ArticuloId = item.ArticuloId,
                    Cantidad = item.Cantidad,
                    PrecioUnitario = item.PrecioUnitario
                });
            }

            // 6. Guardar todo
            _context.Venta.Add(venta);
            await _context.SaveChangesAsync();

            // 7. Limpiar carrito
            HttpContext.Session.Remove("Carrito");

            // 8. Mensaje de confirmación
            TempData["VentaId"] = venta.Id;
            TempData["Success"] = "¡Compra realizada con éxito!";

            return RedirectToAction("CompraExitosa");
        }


        public IActionResult CompraExitosa()
        {
            if (TempData["VentaId"] == null)
                return RedirectToAction("UserIndex", "Articulos");

            int ventaId = (int)TempData["VentaId"];

            var venta = _context.Venta
                .Include(v => v.Usuario)
                .Include(v => v.DetallesVenta)
                    .ThenInclude(d => d.Articulo)
                .FirstOrDefault(v => v.Id == ventaId);

            return View(venta);
        }


    }
}
