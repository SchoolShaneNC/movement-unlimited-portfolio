using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovementUnlimited_Remake.Data.MUMigrations
{
    /// <inheritdoc />
    public partial class AddIdentityUserIdToStaff : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Staffs",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Staffs");
        }
    }
}
