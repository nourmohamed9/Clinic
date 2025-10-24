using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinic.Migrations
{
    /// <inheritdoc />
    public partial class @new : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PatientcsId",
                table: "Appointment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_PatientcsId",
                table: "Appointment",
                column: "PatientcsId");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_doctors_DoctorId",
                table: "Appointment",
                column: "DoctorId",
                principalTable: "doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_patientcs_PatientcsId",
                table: "Appointment",
                column: "PatientcsId",
                principalTable: "patientcs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_doctors_DoctorId",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_patientcs_PatientcsId",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_PatientcsId",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "PatientcsId",
                table: "Appointment");
        }
    }
}
