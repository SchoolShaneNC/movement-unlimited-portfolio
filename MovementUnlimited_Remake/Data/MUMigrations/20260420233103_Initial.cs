using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MovementUnlimited_Remake.Data.MUMigrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Apparatuses",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Apparatuses", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departments", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Helps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Title = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Helps", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Props",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Props", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "SessionTypes",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionTypes", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Staffs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdentityUserId = table.Column<string>(type: "TEXT", nullable: true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PIN = table.Column<string>(type: "TEXT", nullable: false),
                    DepartmentID = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Staffs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Staffs_Departments_DepartmentID",
                        column: x => x.DepartmentID,
                        principalTable: "Departments",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FirstName = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DOB = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    MedicalHistoryURL = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    StaffID = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Clients_Staffs_StaffID",
                        column: x => x.StaffID,
                        principalTable: "Staffs",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateTable(
                name: "Sessions",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    SessionDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    SessionStatus = table.Column<int>(type: "INTEGER", nullable: false),
                    SessionTypeID = table.Column<int>(type: "INTEGER", nullable: false),
                    Template = table.Column<int>(type: "INTEGER", nullable: false),
                    AdminNote = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    AdminInitial = table.Column<string>(type: "TEXT", nullable: true),
                    IsPaid = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsCancelled = table.Column<bool>(type: "INTEGER", nullable: false),
                    SessionPerWeek = table.Column<int>(type: "INTEGER", nullable: false),
                    HasNextAppointment = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasCommProgress = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsReferredExternally = table.Column<bool>(type: "INTEGER", nullable: false),
                    ReferredBy = table.Column<string>(type: "TEXT", nullable: true),
                    IsReadyToProgress = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsCourseCorrectionNeed = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsTeamConsult = table.Column<bool>(type: "INTEGER", nullable: false),
                    OngoingAmountUsed = table.Column<double>(type: "REAL", nullable: true),
                    InsuranceCompany = table.Column<string>(type: "TEXT", nullable: true),
                    CoverageAmountPerYear = table.Column<double>(type: "REAL", nullable: true),
                    PhysioTherapist = table.Column<string>(type: "TEXT", nullable: true),
                    CoverageResets = table.Column<DateTime>(type: "TEXT", nullable: true),
                    CoverageShared = table.Column<string>(type: "TEXT", nullable: true),
                    HasCommWithPhysio = table.Column<bool>(type: "INTEGER", nullable: false),
                    CommWithPhysio = table.Column<int>(type: "INTEGER", nullable: false),
                    GearBar = table.Column<int>(type: "INTEGER", nullable: true),
                    StopperSetting = table.Column<int>(type: "INTEGER", nullable: true),
                    HeadRest = table.Column<string>(type: "TEXT", nullable: true),
                    StrapHandle = table.Column<int>(type: "INTEGER", nullable: true),
                    HasTowel = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasPosturePillow = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasHeadPad = table.Column<bool>(type: "INTEGER", nullable: false),
                    HasRubberPads = table.Column<bool>(type: "INTEGER", nullable: false),
                    ClientID = table.Column<int>(type: "INTEGER", nullable: false),
                    StaffID = table.Column<int>(type: "INTEGER", nullable: false),
                    GroupID = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sessions", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Sessions_Clients_ClientID",
                        column: x => x.ClientID,
                        principalTable: "Clients",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sessions_SessionTypes_SessionTypeID",
                        column: x => x.SessionTypeID,
                        principalTable: "SessionTypes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Sessions_Staffs_StaffID",
                        column: x => x.StaffID,
                        principalTable: "Staffs",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SessionExercises",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Spring = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    Exercise = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    Comments = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    SessionID = table.Column<int>(type: "INTEGER", nullable: false),
                    ApparatusID = table.Column<int>(type: "INTEGER", nullable: true),
                    PropID = table.Column<int>(type: "INTEGER", nullable: true),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionExercises", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SessionExercises_Apparatuses_ApparatusID",
                        column: x => x.ApparatusID,
                        principalTable: "Apparatuses",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionExercises_Props_PropID",
                        column: x => x.PropID,
                        principalTable: "Props",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SessionExercises_Sessions_SessionID",
                        column: x => x.SessionID,
                        principalTable: "Sessions",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SessionSOAPs",
                columns: table => new
                {
                    ID = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Goals = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    HealthHistory = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    GeneralComments = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    SubjectiveReports = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    ObjectiveFindings = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    Plan = table.Column<string>(type: "TEXT", maxLength: 255, nullable: true),
                    SessionID = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "TEXT", nullable: true),
                    UpdatedBy = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    UpdatedOn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SessionSOAPs", x => x.ID);
                    table.ForeignKey(
                        name: "FK_SessionSOAPs_Sessions_SessionID",
                        column: x => x.SessionID,
                        principalTable: "Sessions",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clients_StaffID",
                table: "Clients",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_SessionExercises_ApparatusID",
                table: "SessionExercises",
                column: "ApparatusID");

            migrationBuilder.CreateIndex(
                name: "IX_SessionExercises_PropID",
                table: "SessionExercises",
                column: "PropID");

            migrationBuilder.CreateIndex(
                name: "IX_SessionExercises_SessionID",
                table: "SessionExercises",
                column: "SessionID");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_ClientID",
                table: "Sessions",
                column: "ClientID");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_SessionTypeID",
                table: "Sessions",
                column: "SessionTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Sessions_StaffID",
                table: "Sessions",
                column: "StaffID");

            migrationBuilder.CreateIndex(
                name: "IX_SessionSOAPs_SessionID",
                table: "SessionSOAPs",
                column: "SessionID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_DepartmentID",
                table: "Staffs",
                column: "DepartmentID");

            migrationBuilder.CreateIndex(
                name: "IX_Staffs_PIN",
                table: "Staffs",
                column: "PIN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Helps");

            migrationBuilder.DropTable(
                name: "SessionExercises");

            migrationBuilder.DropTable(
                name: "SessionSOAPs");

            migrationBuilder.DropTable(
                name: "Apparatuses");

            migrationBuilder.DropTable(
                name: "Props");

            migrationBuilder.DropTable(
                name: "Sessions");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "SessionTypes");

            migrationBuilder.DropTable(
                name: "Staffs");

            migrationBuilder.DropTable(
                name: "Departments");
        }
    }
}
