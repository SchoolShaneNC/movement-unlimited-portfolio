using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovementUnlimited_Remake.Data.MUMigrations
{
    /// <inheritdoc />
    public partial class AddDOBToStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "DOB",
                table: "Staffs",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DOB",
                table: "Staffs");
        }
    }
}
