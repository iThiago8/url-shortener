using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UrlShortener.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EditingUrlCLicksTableName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_urlClicks",
                table: "urlClicks");

            migrationBuilder.RenameTable(
                name: "urlClicks",
                newName: "UrlClicks");

            migrationBuilder.AddPrimaryKey(
                name: "PK_UrlClicks",
                table: "UrlClicks",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_UrlClicks_ShortUrlId",
                table: "UrlClicks",
                column: "ShortUrlId");

            migrationBuilder.AddForeignKey(
                name: "FK_UrlClicks_ShortUrls_ShortUrlId",
                table: "UrlClicks",
                column: "ShortUrlId",
                principalTable: "ShortUrls",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UrlClicks_ShortUrls_ShortUrlId",
                table: "UrlClicks");

            migrationBuilder.DropPrimaryKey(
                name: "PK_UrlClicks",
                table: "UrlClicks");

            migrationBuilder.DropIndex(
                name: "IX_UrlClicks_ShortUrlId",
                table: "UrlClicks");

            migrationBuilder.RenameTable(
                name: "UrlClicks",
                newName: "urlClicks");

            migrationBuilder.AddPrimaryKey(
                name: "PK_urlClicks",
                table: "urlClicks",
                column: "Id");
        }
    }
}
