using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AppPruebaWeb1.Models
{
    public class Articulo
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre del artículo")]
        [StringLength(100)]
        public string Nombre { get; set; }

        
        public string Descripcion { get; set; } = string.Empty;

        [Range(1, 100000, ErrorMessage = "El precio debe estar entre 1 y 100000")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Precio { get; set; }

        public int Stock {  get; set; } = 0;

        // Relación con Categoria
        [Display(Name = "Categoría")]
        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]
        [ValidateNever]
        public Categoria Categoria { get; set; }

        // Relación con proveedor
        public int? ProveedorId { get; set; }

        [ForeignKey("ProveedorId")]
        [ValidateNever]
        public Proveedor? Proveedor { get; set; }

        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    }
}
