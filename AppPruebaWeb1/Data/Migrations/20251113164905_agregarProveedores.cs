using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AppPruebaWeb1.Data.Migrations
{
    /// <inheritdoc />
    public partial class agregarProveedores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProveedorId",
                table: "Articulo",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Proveedor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(75)", maxLength: 75, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Proveedor", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Articulo_ProveedorId",
                table: "Articulo",
                column: "ProveedorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Articulo_Proveedor_ProveedorId",
                table: "Articulo",
                column: "ProveedorId",
                principalTable: "Proveedor",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Articulo_Proveedor_ProveedorId",
                table: "Articulo");

            migrationBuilder.DropTable(
                name: "Proveedor");

            migrationBuilder.DropIndex(
                name: "IX_Articulo_ProveedorId",
                table: "Articulo");

            migrationBuilder.DropColumn(
                name: "ProveedorId",
                table: "Articulo");
        }
    }
}
