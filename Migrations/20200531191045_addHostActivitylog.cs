using Microsoft.EntityFrameworkCore.Migrations;

namespace Portal.Migrations
{
    public partial class addHostActivitylog : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "HostMachine",
                table: "ActivityLog",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HostMachine",
                table: "ActivityLog");
        }
    }
}
