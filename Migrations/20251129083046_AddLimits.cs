using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EdzoSeged.Migrations
{
    /// <inheritdoc />
    public partial class AddLimits : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProgressRecords_Users_UserId",
                table: "ProgressRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_UserHeights_Users_UserId",
                table: "UserHeights");

            migrationBuilder.DropForeignKey(
                name: "FK_Users_Users_CoachId",
                table: "Users");

            migrationBuilder.DropForeignKey(
                name: "FK_UserWorkoutSelections_Users_UserId",
                table: "UserWorkoutSelections");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutPlans_Users_CoachId",
                table: "WorkoutPlans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "AppUser");

            migrationBuilder.RenameIndex(
                name: "IX_Users_Email",
                table: "AppUser",
                newName: "IX_AppUser_Email");

            migrationBuilder.RenameIndex(
                name: "IX_Users_CoachId",
                table: "AppUser",
                newName: "IX_AppUser_CoachId");

            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "AppUser",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                collation: "SQL_Latin1_General_CP1_CS_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldCollation: "SQL_Latin1_General_CP1_CS_AS");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "AppUser",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AppUser",
                table: "AppUser",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AppUser_AppUser_CoachId",
                table: "AppUser",
                column: "CoachId",
                principalTable: "AppUser",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressRecords_AppUser_UserId",
                table: "ProgressRecords",
                column: "UserId",
                principalTable: "AppUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserHeights_AppUser_UserId",
                table: "UserHeights",
                column: "UserId",
                principalTable: "AppUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserWorkoutSelections_AppUser_UserId",
                table: "UserWorkoutSelections",
                column: "UserId",
                principalTable: "AppUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutPlans_AppUser_CoachId",
                table: "WorkoutPlans",
                column: "CoachId",
                principalTable: "AppUser",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AppUser_AppUser_CoachId",
                table: "AppUser");

            migrationBuilder.DropForeignKey(
                name: "FK_ProgressRecords_AppUser_UserId",
                table: "ProgressRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_UserHeights_AppUser_UserId",
                table: "UserHeights");

            migrationBuilder.DropForeignKey(
                name: "FK_UserWorkoutSelections_AppUser_UserId",
                table: "UserWorkoutSelections");

            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutPlans_AppUser_CoachId",
                table: "WorkoutPlans");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AppUser",
                table: "AppUser");

            migrationBuilder.RenameTable(
                name: "AppUser",
                newName: "Users");

            migrationBuilder.RenameIndex(
                name: "IX_AppUser_Email",
                table: "Users",
                newName: "IX_Users_Email");

            migrationBuilder.RenameIndex(
                name: "IX_AppUser_CoachId",
                table: "Users",
                newName: "IX_Users_CoachId");

            migrationBuilder.AlterColumn<string>(
                name: "Username",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                collation: "SQL_Latin1_General_CP1_CS_AS",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldCollation: "SQL_Latin1_General_CP1_CS_AS");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ProgressRecords_Users_UserId",
                table: "ProgressRecords",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_UserHeights_Users_UserId",
                table: "UserHeights",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Users_CoachId",
                table: "Users",
                column: "CoachId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserWorkoutSelections_Users_UserId",
                table: "UserWorkoutSelections",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutPlans_Users_CoachId",
                table: "WorkoutPlans",
                column: "CoachId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
