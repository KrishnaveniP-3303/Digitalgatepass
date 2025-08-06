using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Digitalgatepass.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class exitedcolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ExitedAt",
                table: "PermissionReqs",
                type: "TIMESTAMP(7)",
                nullable: true
            );

            migrationBuilder.UpdateData(
                table: "OfficeStaffs",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$9ZOVxaMLIF4f9AJ/6L3WMOqJNY4kVdJ3QpIQTNYMXoGAIGpg442jO"
            );
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "ExitedAt", table: "PermissionReqs");

            migrationBuilder.UpdateData(
                table: "OfficeStaffs",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$1qWgKUVFQXZ7Vn08JvMC..Dod5BgqS7kqRDuUSWzWB2uqMozT0i52"
            );
        }
    }
}
