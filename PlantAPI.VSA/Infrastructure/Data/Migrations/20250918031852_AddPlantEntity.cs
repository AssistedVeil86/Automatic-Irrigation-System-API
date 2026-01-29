using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlantAPI.VSA.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlantEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plant_Users_UserId",
                table: "Plant");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Plant",
                table: "Plant");

            migrationBuilder.RenameTable(
                name: "Plant",
                newName: "Plants");

            migrationBuilder.RenameIndex(
                name: "IX_Plant_UserId",
                table: "Plants",
                newName: "IX_Plants_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Plants",
                table: "Plants",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 9, 17, 21, 18, 52, 131, DateTimeKind.Local).AddTicks(8785), "$2a$11$HUyG0zzj05Rs8kmjkw6jeeh9zbIQZh52LsZkgzxGdh22R/ZvoJlCW", new DateTime(2025, 9, 17, 21, 18, 52, 131, DateTimeKind.Local).AddTicks(8820) });

            migrationBuilder.AddForeignKey(
                name: "FK_Plants_Users_UserId",
                table: "Plants",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Plants_Users_UserId",
                table: "Plants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Plants",
                table: "Plants");

            migrationBuilder.RenameTable(
                name: "Plants",
                newName: "Plant");

            migrationBuilder.RenameIndex(
                name: "IX_Plants_UserId",
                table: "Plant",
                newName: "IX_Plant_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Plant",
                table: "Plant",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 9, 17, 20, 44, 10, 200, DateTimeKind.Local).AddTicks(2449), "$2a$11$8aSarjVbh9qXN0GpiDJyoev6i8dTYj6vs9ntccEWHeNtvr4pNPJZu", new DateTime(2025, 9, 17, 20, 44, 10, 200, DateTimeKind.Local).AddTicks(2498) });

            migrationBuilder.AddForeignKey(
                name: "FK_Plant_Users_UserId",
                table: "Plant",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
