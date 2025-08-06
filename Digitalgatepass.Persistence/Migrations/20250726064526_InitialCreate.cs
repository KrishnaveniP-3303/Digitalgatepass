using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Digitalgatepass.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Notifications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    ReceiverUserId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Message = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    SentAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    IsRead = table.Column<bool>(type: "NUMBER(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notifications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfficeStaffs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    UserName = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Password = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Email = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Role = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Department = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficeStaffs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OfficeUsers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    BioId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    FullName = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    PhoneNumber = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    Department = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    PhotoBlob = table.Column<byte[]>(type: "BLOB", nullable: true),
                    ManagerId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficeUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OfficeUsers_OfficeStaffs_ManagerId",
                        column: x => x.ManagerId,
                        principalTable: "OfficeStaffs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PermissionReqs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "NUMBER(10)", nullable: false)
                        .Annotation("Oracle:Identity", "START WITH 1 INCREMENT BY 1"),
                    StaffId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    Reason = table.Column<string>(type: "NVARCHAR2(2000)", nullable: true),
                    Date = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    OutTime = table.Column<TimeSpan>(type: "INTERVAL DAY(8) TO SECOND(7)", nullable: false),
                    Status = table.Column<string>(type: "NVARCHAR2(2000)", nullable: false),
                    RequestedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: false),
                    ApprovedAt = table.Column<DateTime>(type: "TIMESTAMP(7)", nullable: true),
                    OfficeUserId = table.Column<int>(type: "NUMBER(10)", nullable: false),
                    ManagerId = table.Column<int>(type: "NUMBER(10)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionReqs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermissionReqs_OfficeUsers_OfficeUserId",
                        column: x => x.OfficeUserId,
                        principalTable: "OfficeUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PermissionReqs_OfficeUsers_StaffId",
                        column: x => x.StaffId,
                        principalTable: "OfficeUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "OfficeStaffs",
                columns: new[] { "Id", "Department", "Email", "Password", "Role", "UserName" },
                values: new object[] { 1, "Administration", "admin@example.com", "$2a$11$1qWgKUVFQXZ7Vn08JvMC..Dod5BgqS7kqRDuUSWzWB2uqMozT0i52", "Admin", "admin" });

            migrationBuilder.CreateIndex(
                name: "IX_OfficeUsers_ManagerId",
                table: "OfficeUsers",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionReqs_OfficeUserId",
                table: "PermissionReqs",
                column: "OfficeUserId");

            migrationBuilder.CreateIndex(
                name: "IX_PermissionReqs_StaffId",
                table: "PermissionReqs",
                column: "StaffId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notifications");

            migrationBuilder.DropTable(
                name: "PermissionReqs");

            migrationBuilder.DropTable(
                name: "OfficeUsers");

            migrationBuilder.DropTable(
                name: "OfficeStaffs");
        }
    }
}
