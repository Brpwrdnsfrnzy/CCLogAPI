using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CCLogAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddLogCustOrderNoColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('Log', 'CustOrderNo') IS NULL
BEGIN
    ALTER TABLE [Log]
    ADD [CustOrderNo] varchar(50) NULL;
END
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF COL_LENGTH('Log', 'CustOrderNo') IS NOT NULL
BEGIN
    ALTER TABLE [Log] DROP COLUMN [CustOrderNo];
END
");
        }
    }
}
