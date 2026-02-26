using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using AppPruebaWeb1.Models;

namespace AppPruebaWeb1.Services.PDF
{
    public class TicketVentaPdf : IDocument
    {
        private readonly Venta _venta;
        public TicketVentaPdf(Venta venta)
        {
            _venta = venta;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.Margin(30);

                page.Header()
                    .Text("TICKET DE COMPRA")
                    .FontSize(20)
                    .Bold()
                    .AlignCenter();

                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    col.Item().Text($"Fecha: {_venta.Fecha}");
                    col.Item().Text($"Cliente: {_venta.Usuario.UserName}");
                    col.Item().Text($"Email: {_venta.Usuario.Email}");

                    col.Item().LineHorizontal(1);

                    col.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(2);
                        });

                        table.Header(header =>
                        {
                            header.Cell().Text("Artículo").Bold();
                            header.Cell().Text("Cant").Bold();
                            header.Cell().Text("P.Unit").Bold();
                            header.Cell().Text("Subtotal").Bold();
                        });

                        foreach (var d in _venta.DetallesVenta)
                        {
                            table.Cell().Text(d.Articulo.Nombre);
                            table.Cell().Text(d.Cantidad.ToString());
                            table.Cell().Text($"${d.PrecioUnitario:F2}");
                            table.Cell().Text($"${(d.Cantidad * d.PrecioUnitario):F2}");
                        }
                    });

                    col.Item().LineHorizontal(1);

                    col.Item().AlignRight().Text($"TOTAL: ${_venta.Total:F2}")
                        .FontSize(14)
                        .Bold();
                });

                page.Footer()
                    .AlignCenter()
                    .Text("Gracias por su compra")
                    .FontSize(10);
            });
        }
    }

}
