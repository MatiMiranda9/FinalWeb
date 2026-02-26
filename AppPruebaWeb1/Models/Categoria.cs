using Microsoft.AspNetCore.Mvc; // necesario para [ValidateNever]
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppPruebaWeb1.Models
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre de la categoría")]
        [StringLength(50)]
        public string Nombre { get; set; }

        // Relación con Articulos (no se valida en formularios)
        public ICollection<Articulo> Articulos { get; set; } = new List<Articulo>();
    }
}
