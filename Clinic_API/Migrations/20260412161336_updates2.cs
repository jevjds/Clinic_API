using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinic_API.Migrations
{
    /// <inheritdoc />
    public partial class updates2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "Bookings");

            migrationBuilder.RenameColumn(
                name: "PrescriptionImagePath",
                table: "RecordsDataForPatient",
                newName: "Symptoms");

            migrationBuilder.RenameColumn(
                name: "AnalysisPdfPath",
                table: "RecordsDataForPatient",
                newName: "Notes");

            migrationBuilder.RenameColumn(
                name: "AnalysisImagesPath",
                table: "RecordsDataForPatient",
                newName: "MedicineType");

            migrationBuilder.AddColumn<string>(
                name: "Diagnosis",
                table: "RecordsDataForPatient",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "MdeicationTimes",
                table: "RecordsDataForPatient",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Diagnosis",
                table: "RecordsDataForPatient");

            migrationBuilder.DropColumn(
                name: "MdeicationTimes",
                table: "RecordsDataForPatient");

            migrationBuilder.RenameColumn(
                name: "Symptoms",
                table: "RecordsDataForPatient",
                newName: "PrescriptionImagePath");

            migrationBuilder.RenameColumn(
                name: "Notes",
                table: "RecordsDataForPatient",
                newName: "AnalysisPdfPath");

            migrationBuilder.RenameColumn(
                name: "MedicineType",
                table: "RecordsDataForPatient",
                newName: "AnalysisImagesPath");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
