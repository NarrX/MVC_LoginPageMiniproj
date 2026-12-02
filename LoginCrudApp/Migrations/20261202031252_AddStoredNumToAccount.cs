using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoginCrudApp.Migrations
{
    /// <inheritdoc />
    public partial class AddStoredNumToAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StoredNum",
                table: "Accounts",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StoredNum",
                table: "Accounts");
        }
    }
}
