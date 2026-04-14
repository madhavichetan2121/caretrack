using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareTrack.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddAppointmentIsCanceled : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCanceled",
                table: "Appointments",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCanceled",
                table: "Appointments");
        }
    }
}
