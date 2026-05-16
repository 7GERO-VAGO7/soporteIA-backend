using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoporteIA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RegistroAcceso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RegistrosAcceso",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FechaEntrada = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaSalida = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Departamento = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    AccesoBloqueado = table.Column<bool>(type: "bit", nullable: false),
                    MotivoBloqueado = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    TipoRegistro = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RegistrosAcceso", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RegistrosAcceso_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$WgT2NAV7kxoLsQygLGa9NOZn7zY3n1xeuL6i2tdQ6sYCVMyWfsFDu");

            migrationBuilder.CreateIndex(
                name: "IX_RegistrosAcceso_UsuarioId",
                table: "RegistrosAcceso",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RegistrosAcceso");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"),
                column: "PasswordHash",
                value: "$2a$11$ie.nO9BBwS8hdWh9Jp4sIO8BhFEQJ9H6S9lVIQ/N/jtDnX3hD8T4u");
        }
    }
}
