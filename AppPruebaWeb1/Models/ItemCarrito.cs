namespace AppPruebaWeb1.Models
{
    public class ItemCarrito
    {
        public int ArticuloId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public decimal PrecioUnitario { get; set; }
        public int Cantidad { get; set; }

        public decimal Subtotal => PrecioUnitario * Cantidad;
    }

}
