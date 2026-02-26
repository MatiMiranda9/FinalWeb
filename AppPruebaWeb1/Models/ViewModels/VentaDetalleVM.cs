using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;

namespace AppPruebaWeb1.Models.ViewModels
{
    public class VentaDetalleVM
    {
        public Venta Venta { get; set; }
        public IEnumerable<IdentityUser> ListaClientes { get; set; } = new List<IdentityUser>();
        public IEnumerable<Articulo> ListaArticulos { get; set; } = new List<Articulo>();
        public List<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}
