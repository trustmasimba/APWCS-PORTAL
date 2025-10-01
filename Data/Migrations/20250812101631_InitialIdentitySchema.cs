using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialIdentitySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FailedOtpAttempts",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "LastOtpIpAddress",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastOtpRequestTime",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastOtpResendAttempt",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OtpLockoutEnd",
                table: "AspNetUsers",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OtpResendAttemptCount",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FailedOtpAttempts",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastOtpIpAddress",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastOtpRequestTime",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastOtpResendAttempt",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "OtpLockoutEnd",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "OtpResendAttemptCount",
                table: "AspNetUsers");
        }
    }
}
