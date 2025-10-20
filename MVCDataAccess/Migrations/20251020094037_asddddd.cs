using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MVCDataAccess.Migrations
{
    /// <inheritdoc />
    public partial class asddddd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "d2d1406a-91b2-44a4-9087-a90e24f1d197", "AQAAAAIAAYagAAAAEFqZYrmAEeq9FMguhucdr+FIYsX5V3UqV1Rgi7jHfWB9jJdiPoE+xbCj6LtXLukxbQ==", "d2db695c-29c3-48e4-91a2-b321aea48d6b" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "100",
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "9958cb9f-dc8a-44ce-aa7a-c5d70935a39e", "AQAAAAIAAYagAAAAEPUWEbuvzajGKpPS+HDLqfS9I/82MouAzv9PtQi3+QpFOxnrQ0bcT+fh6N19zM24Lw==", "a1a6898d-07f2-4f63-8c91-64e3d3291748" });
        }
    }
}
