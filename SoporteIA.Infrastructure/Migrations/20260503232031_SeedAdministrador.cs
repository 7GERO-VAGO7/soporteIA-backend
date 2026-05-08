using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoporteIA.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdministrador : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "Activo", "CreadoEn", "Departamento", "DiasHabiles", "Email", "HorarioFin", "HorarioInicio", "Nombre", "PasswordHash", "Rol" },
                values: new object[] { new Guid("00000000-0000-0000-0000-000000000001"), true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "TI", "Lunes,Martes,Miercoles,Jueves,Viernes", "admin@soporteia.com", new TimeSpan(0, 17, 0, 0, 0), new TimeSpan(0, 8, 0, 0, 0), "Administrador", "$2a$11$ie.nO9BBwS8hdWh9Jp4sIO8BhFEQJ9H6S9lVIQ/N/jtDnX3hD8T4u", "Administrador" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));
        }
    }
}
