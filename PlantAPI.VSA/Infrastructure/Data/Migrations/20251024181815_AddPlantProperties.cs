using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlantAPI.VSA.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPlantProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IrrigationDemand",
                table: "Plants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SunDemand",
                table: "Plants",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Plants",
                type: "nvarchar(120)",
                maxLength: 120,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 10, 24, 12, 18, 14, 487, DateTimeKind.Local).AddTicks(1633), "$2a$11$zv22M6EKQjUfmqh83wi.c.q17/UwtzECIeNCCji25TGMVtBaHKq5u", new DateTime(2025, 10, 24, 12, 18, 14, 487, DateTimeKind.Local).AddTicks(1689) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IrrigationDemand",
                table: "Plants");

            migrationBuilder.DropColumn(
                name: "SunDemand",
                table: "Plants");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Plants");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedAt", "PasswordHash", "UpdatedAt" },
                values: new object[] { new DateTime(2025, 9, 18, 11, 19, 50, 472, DateTimeKind.Local).AddTicks(2085), "$2a$11$XhMgK/v0o2pyf0T/tnTJ5eacu/ljfN4arbTn8wx483puC.OQyvl8i", new DateTime(2025, 9, 18, 11, 19, 50, 472, DateTimeKind.Local).AddTicks(2138) });
        }
    }
}
