using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoginCrudApp.Migrations
{
    /// <inheritdoc />
    public partial class AddAccountInfoView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                CREATE OR ALTER VIEW dbo.vw_AccountInfoView
                AS
                SELECT
                    a.Id,
                    b.Id AS AccountId,
                    b.Username,
                    a.EntryName,
                    a.Address,
                    a.PhoneNum
                FROM dbo.AccountInfos AS a
                LEFT JOIN dbo.Accounts AS b
                    ON a.AccountId = b.Id;
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DROP VIEW IF EXISTS dbo.vw_AccountInfoView;
            ");
        }
    }
}