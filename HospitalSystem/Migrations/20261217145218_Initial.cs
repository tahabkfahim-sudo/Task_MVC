using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HospitalSystem.Migrations;

/// <inheritdoc />
public partial class _20261217145218_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Doctors",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Specialization = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Img = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Doctors", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Appointments",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PatientName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                AppointmentDate = table.Column<DateTime>(type: "date", nullable: false),
                AppointmentTime = table.Column<TimeSpan>(type: "time", nullable: false),
                DoctorId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointments", x => x.Id);
                table.ForeignKey(
                    name: "FK_Appointments_Doctors_DoctorId",
                    column: x => x.DoctorId,
                    principalTable: "Doctors",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Doctors",
            columns: new[] { "Id", "Img", "Name", "Specialization" },
            values: new object[,]
            {
                { 1, "doctor1.jpg", "Dr Ahmed Hassan", "Cardiology" },
                { 2, "doctor2.jpg", "Dr Mohamed Khaled", "Dermatology" },
                { 3, "doctor3.jpg", "Dr Ali Mohamed", "Dentistry" },
                { 4, "doctor4.jpg", "Dr Samir Ebrahim", "Pediatrics" },
                { 5, "doctor5.jpg", "Dr Karim Adel", "Neurology" },
                { 6, "doctor6.jpg", "Dr Nour Hassan", "Orthopedics" },
                { 7, "doctor3.jpg", "Dr Omar Farouk", "Cardiology" },
                { 8, "doctor5.jpg", "Dr Youssef Mostafa", "Pediatrics" },
                { 9, "doctor6.jpg", "Dr Hany Saeed", "Neurology" },
                { 10, "doctor1.jpg", "Dr Tarek Nabil", "Dermatology" },
                { 11, "doctor4.jpg", "Dr Mahmoud Fathy", "Orthopedics" },
                { 12, "doctor2.jpg", "Dr Amr Ashraf", "Dentistry" }
            });

        migrationBuilder.InsertData(
            table: "Appointments",
            columns: new[] { "Id", "AppointmentDate", "AppointmentTime", "DoctorId", "PatientName" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 10, 0, 0, 0), 1, "Patient 1" },
                { 2, new DateTime(2026, 3, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 9, 30, 0, 0), 4, "Patient 2" },
                { 3, new DateTime(2026, 3, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 14, 0, 0, 0), 6, "Patient 3" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_Appointments_DoctorId_AppointmentDate_AppointmentTime",
            table: "Appointments",
            columns: new[] { "DoctorId", "AppointmentDate", "AppointmentTime" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Appointments");

        migrationBuilder.DropTable(
            name: "Doctors");
    }
}
