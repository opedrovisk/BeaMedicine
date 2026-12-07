using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BeaMedicine.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddOriginalAppointmentDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "OriginalAppointmentDate",
                table: "Appointments",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OriginalAppointmentDate",
                table: "Appointments");
        }
    }
}
