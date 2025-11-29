using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clinic.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPatientNumber : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Step 1: Add column without unique constraint (nullable first)
            migrationBuilder.AddColumn<string>(
                name: "PatientNumber",
                table: "Patients",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                defaultValue: null);

            // Step 2: Populate PatientNumber for existing records using SQL with CTE
            migrationBuilder.Sql(@"
                WITH numbered_patients AS (
                    SELECT ""Id"", 
                           'P' || LPAD(ROW_NUMBER() OVER (ORDER BY ""CreatedAt"")::text, 3, '0') AS patient_number
                    FROM ""Patients""
                    WHERE ""PatientNumber"" IS NULL
                )
                UPDATE ""Patients"" p
                SET ""PatientNumber"" = np.patient_number
                FROM numbered_patients np
                WHERE p.""Id"" = np.""Id"";
            ");

            // Step 3: Make column not nullable
            migrationBuilder.AlterColumn<string>(
                name: "PatientNumber",
                table: "Patients",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            // Step 4: Create unique index
            migrationBuilder.CreateIndex(
                name: "IX_Patients_PatientNumber",
                table: "Patients",
                column: "PatientNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Patients_PatientNumber",
                table: "Patients");

            migrationBuilder.DropColumn(
                name: "PatientNumber",
                table: "Patients");
        }
    }
}
