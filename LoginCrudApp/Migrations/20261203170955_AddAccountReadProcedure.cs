using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoginCrudApp.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountReadProcedure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER PROCEDURE dbo.usp_GetAllAccounts
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT Id, Username, Password, StoredNum
                    FROM dbo.Accounts;
                END");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.usp_GetAllAccounts;");
        }
    }
}
