using AppPruebaWeb1.Data;
using AppPruebaWeb1.Models;
using AppPruebaWeb1.Models.ViewModels;
using AppPruebaWeb1.Services.PDF;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;

public class VentasController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<IdentityUser> _userManager;
    public VentasController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }


    // GET: Ventas
    public async Task<IActionResult> Index()
    {
        var ventas = await _context.VentasSP
            .FromSqlRaw("EXEC sp_ListadoVentas")
            .ToListAsync();

        return View(ventas);
    }

    // GET: Ventas/Create
    public async Task<IActionResult> Create()
    {
        var clientes = (await _userManager.GetUsersInRoleAsync("Cliente"))
        .Select(u => new IdentityUser
        {
            Id = u.Id,
            UserName = $"{u.UserName} ({u.Email})"
        });

        var vm = new VentaDetalleVM
        {
            Venta = new Venta(),
            ListaClientes = clientes,
            ListaArticulos = _context.Articulo
                .Include(a => a.Categoria)
                .AsNoTracking()
                .ToList()
        };

        return View(vm);
    }

    // POST: Ventas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VentaDetalleVM vm)
    {

        vm.Detalles = vm.Detalles?
            .Where(d => d.ArticuloId > 0 && d.Cantidad > 0)
            .ToList() ?? new List<DetalleVenta>();

        var idsArt = vm.Detalles.Select(d => d.ArticuloId).Distinct().ToList();
        var precios = await _context.Articulo
            .Where(a => idsArt.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => a.Precio);

        foreach (var d in vm.Detalles)
            d.PrecioUnitario = precios.TryGetValue(d.ArticuloId, out var p) ? p : 0m;

        // 3) Calcular total en servidor
        vm.Venta ??= new Venta();
        vm.Venta.Fecha = DateTime.Now;
        vm.Venta.Total = vm.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

        // 4) Validaciones mínimas
        if (vm.Venta.UsuarioId is null)
            ModelState.AddModelError("Venta.ClienteId", "Debe seleccionar un cliente.");
        if (vm.Detalles.Count == 0)
            ModelState.AddModelError("", "Debe agregar al menos un artículo.");

        ModelState.Remove("Venta.Total");
        ModelState.Remove("Venta.Cliente");
        for (int i = 0; i < vm.Detalles.Count; i++)
        {
            ModelState.Remove($"Detalles[{i}].Venta");
            ModelState.Remove($"Detalles[{i}].Articulo");
            ModelState.Remove($"Detalles[{i}].PrecioUnitario"); // lo seteamos en servidor
        }

        if (!ModelState.IsValid)
        {
            // Volver a cargar combos para la vista
            vm.ListaClientes = _context.Users.AsNoTracking().ToList();
            vm.ListaArticulos = _context.Articulo.AsNoTracking().ToList();

            return View(vm);
        }

        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            _context.Venta.Add(vm.Venta);
            await _context.SaveChangesAsync(); // genera Id

            foreach (var d in vm.Detalles)
            {
                d.VentaId = vm.Venta.Id;
                _context.DetalleVenta.Add(d);
            }
            await _context.SaveChangesAsync();

            await tx.CommitAsync();
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            await tx.RollbackAsync();
            ModelState.AddModelError("", "No se pudo guardar la venta.");
            vm.ListaClientes = _context.Users.AsNoTracking().ToList();
            vm.ListaArticulos = _context.Articulo.AsNoTracking().ToList();
            foreach (var kv in ModelState)
            {
                foreach (var err in kv.Value.Errors)
                {
                    Console.WriteLine($"{kv.Key}: {err.ErrorMessage}");
                }
            }
            return View(vm);
        }
    }



    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var venta = await _context.Venta
            .Include(v => v.Usuario)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.Articulo)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null)
            return NotFound();

        var vm = new VentaDetalleVM
        {
            Venta = venta,
            ListaClientes = await _context.Users.ToListAsync(),
            ListaArticulos = await _context.Articulo.ToListAsync(),
            Detalles = venta.DetallesVenta
                .Select(d => new DetalleVenta
                {
                    Id = d.Id,
                    ArticuloId = d.ArticuloId,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario
                })
                .ToList()
        };

        return View(vm);
    }


    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VentaDetalleVM vm)
    {
        if (id != vm.Venta.Id)
            return NotFound();

        vm.Detalles = vm.Detalles?
            .Where(d => d.ArticuloId > 0 && d.Cantidad > 0)
            .ToList() ?? new List<DetalleVenta>();

        var idsArt = vm.Detalles.Select(d => d.ArticuloId).Distinct().ToList();
        var precios = await _context.Articulo
            .Where(a => idsArt.Contains(a.Id))
            .ToDictionaryAsync(a => a.Id, a => a.Precio);

        foreach (var d in vm.Detalles)
            d.PrecioUnitario = precios.TryGetValue(d.ArticuloId, out var p) ? p : 0m;

        vm.Venta.Total = vm.Detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

        ModelState.Remove("Venta.Total");
        ModelState.Remove("Venta.Cliente");
        for (int i = 0; i < vm.Detalles.Count; i++)
        {
            ModelState.Remove($"Detalles[{i}].Venta");
            ModelState.Remove($"Detalles[{i}].Articulo");
            ModelState.Remove($"Detalles[{i}].PrecioUnitario"); 
        }

        if (!ModelState.IsValid)
        {
            vm.ListaClientes = await _context.Users.ToListAsync();
            vm.ListaArticulos = await _context.Articulo.ToListAsync();
            return View(vm);
        }

        using var tx = await _context.Database.BeginTransactionAsync();
        try
        {
            // Actualizar cabecera
            _context.Update(vm.Venta);
            await _context.SaveChangesAsync();

            // Borrar detalles viejos
            var oldDetalles = _context.DetalleVenta.Where(d => d.VentaId == vm.Venta.Id);
            _context.DetalleVenta.RemoveRange(oldDetalles);
            await _context.SaveChangesAsync();

            // Insertar nuevos detalles
            foreach (var d in vm.Detalles)
            {
                d.VentaId = vm.Venta.Id;
                _context.DetalleVenta.Add(d);
            }
            await _context.SaveChangesAsync();

            await tx.CommitAsync();
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            await tx.RollbackAsync();
            ModelState.AddModelError("", "No se pudo actualizar la venta.");
            vm.ListaClientes = await _context.Users.ToListAsync();
            vm.ListaArticulos = await _context.Articulo.ToListAsync();
            return View(vm);
        }
    }


    // GET: Ventas/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venta = await _context.Venta
            .Include(v => v.Usuario)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.Articulo)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (venta == null)
        {
            return NotFound();
        }

        return View(venta);
    }

    public async Task<IActionResult> Ticket(int id)
    {
        var venta = await _context.Venta
            .Include(v => v.Usuario)
            .Include(v => v.DetallesVenta)
                .ThenInclude(d => d.Articulo)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (venta == null) return NotFound();

        var document = new TicketVentaPdf(venta);
        var pdf = document.GeneratePdf();

        return File(pdf, "application/pdf", $"Ticket_Venta_{id}.pdf");
    }



    // DELETE (simple)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarVentaAjax(int id)
    {
        var venta = await _context.Venta.FindAsync(id);
        if (venta == null)
            return NotFound();

        // Eliminar detalles primero
        var detalles = _context.DetalleVenta.Where(d => d.VentaId == id);
        _context.DetalleVenta.RemoveRange(detalles);
        _context.Venta.Remove(venta);
        await _context.SaveChangesAsync();

        return NoContent(); // Status 204
    }


    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var venta = await _context.Venta.FindAsync(id);
        if (venta != null)
        {
            // eliminar detalles primero para FK
            var detalles = _context.DetalleVenta.Where(d => d.VentaId == id);
            _context.DetalleVenta.RemoveRange(detalles);
            _context.Venta.Remove(venta);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
