using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppPruebaWeb1.Models
{
    public class Proveedor
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Telefono { get; set; }

        [Required]
        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(75)]
        public string Direccion { get; set; }

        // Relación (un proveedor -> varios artículos)
        public ICollection<Articulo> Articulos { get; set; } = new List<Articulo>();
    }
}
