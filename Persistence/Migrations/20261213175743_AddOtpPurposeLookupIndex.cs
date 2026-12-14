using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOtpPurposeLookupIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Purpose",
                table: "OtpCodes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            // Rows created before Purpose was introduced are verification codes.
            migrationBuilder.Sql(
                "UPDATE [OtpCodes] SET [Purpose] = N'EmailVerification' WHERE [Purpose] = N'';");

            migrationBuilder.CreateIndex(
                name: "IX_OtpCodes_Email_Purpose_CreatedAt_Id",
                table: "OtpCodes",
                columns: new[] { "Email", "Purpose", "CreatedAt", "Id" },
                descending: new[] { false, false, true, false });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OtpCodes_Email_Purpose_CreatedAt_Id",
                table: "OtpCodes");

            migrationBuilder.AlterColumn<string>(
                name: "Purpose",
                table: "OtpCodes",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);
        }
    }
}
