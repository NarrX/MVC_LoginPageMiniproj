using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LoginCrudApp.Migrations
{
    /// <inheritdoc />
    public partial class AccountSummaryView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
            CREATE OR ALTER VIEW dbo.vw_AccountSummaries AS
            SELECT
                a.Id,
                a.Username,
                a.Password,
                a.StoredNum,
                CAST(
                    CASE
                    WHEN a.Username IS NOT NULL AND
                    LEN (a.Username) > 0 AND 
                        (
                        LEFT (a.Username, 1) LIKE '[A-Za-z]'
                        OR
                        LEFT (a.Username, 1) LIKE '[0-9]'
                        )
                    THEN 1 ELSE 0
                    END AS bit
                    ) AS FirstCharCheck FROM dbo.Accounts AS a;
            ");

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW IF EXISTS dbo.vw_AccountSummaries;");
        }
    }
}
