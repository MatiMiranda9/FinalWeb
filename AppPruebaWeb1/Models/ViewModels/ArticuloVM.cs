using System.Collections.Generic;

namespace AppPruebaWeb1.Models.ViewModels
{
    public class ArticuloVM
    {
        public Articulo Articulo { get; set; }
        public IEnumerable<Categoria> ListaCategorias { get; set; } = new List<Categoria>();
        public IEnumerable<Proveedor> ListaProveedores { get; set; } = new List<Proveedor>();
    }
}
