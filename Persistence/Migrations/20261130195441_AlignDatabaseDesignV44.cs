using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace exam_system.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlignDatabaseDesignV44 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_Options_SelectedOptionId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_Questions_QuestionId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_QuizAttempts_AttemptId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_DiplomaEnrollments_AspNetUsers_StudentId",
                table: "DiplomaEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_DiplomaEnrollments_Diplomas_DiplomaId",
                table: "DiplomaEnrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Quizzes_Diplomas_DiplomaId",
                table: "Quizzes");

            migrationBuilder.DropTable(
                name: "AttemptResults");

            migrationBuilder.DropIndex(
                name: "IX_Quizzes_DiplomaId",
                table: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_QuizId",
                table: "QuizAttempts");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_StudentId",
                table: "QuizAttempts");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_QuestionId",
                table: "AttemptAnswers");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_SelectedOptionId",
                table: "AttemptAnswers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DiplomaEnrollments",
                table: "DiplomaEnrollments");

            migrationBuilder.DropColumn(
                name: "Duration",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "IsPassed",
                table: "QuizAttempts");

            migrationBuilder.RenameTable(
                name: "DiplomaEnrollments",
                newName: "Enrollments");

            migrationBuilder.RenameColumn(
                name: "StartedAt",
                table: "QuizAttempts",
                newName: "StartTime");

            migrationBuilder.RenameColumn(
                name: "QuestionText",
                table: "Questions",
                newName: "Text");

            migrationBuilder.RenameIndex(
                name: "IX_DiplomaEnrollments_StudentId_DiplomaId",
                table: "Enrollments",
                newName: "IX_Enrollments_StudentId_DiplomaId");

            migrationBuilder.RenameIndex(
                name: "IX_DiplomaEnrollments_DiplomaId",
                table: "Enrollments",
                newName: "IX_Enrollments_DiplomaId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Quizzes",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "draft",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "PassScore",
                table: "Quizzes",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 60.00m,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "DurationMinutes",
                table: "Quizzes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Quizzes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "PublishedAt",
                table: "Quizzes",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Quizzes",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AlterColumn<DateTime>(
                name: "SubmittedAt",
                table: "QuizAttempts",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "QuizAttempts",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "in_progress",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                table: "QuizAttempts",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: true,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)");

            migrationBuilder.AddColumn<int>(
                name: "CurrentQuestionIndex",
                table: "QuizAttempts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "Deadline",
                table: "QuizAttempts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "NavigationVersion",
                table: "QuizAttempts",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "PassScoreSnapshot",
                table: "QuizAttempts",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "Passed",
                table: "QuizAttempts",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QuizTitleSnapshot",
                table: "QuizAttempts",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsCorrect",
                table: "AttemptAnswers",
                type: "bit",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AttemptQuestions",
                columns: table => new
                {
                    AttemptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttemptQuestions", x => new { x.AttemptId, x.QuestionId });
                    table.CheckConstraint("CK_AttemptQuestions_OrderIndex", "[OrderIndex] >= 0");
                    table.ForeignKey(
                        name: "FK_AttemptQuestions_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AttemptQuestions_QuizAttempts_AttemptId",
                        column: x => x.AttemptId,
                        principalTable: "QuizAttempts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AttemptQuestionOptions",
                columns: table => new
                {
                    AttemptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    OrderIndex = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttemptQuestionOptions", x => new { x.AttemptId, x.QuestionId, x.OptionId });
                    table.CheckConstraint("CK_AttemptQuestionOptions_OrderIndex", "[OrderIndex] >= 0");
                    table.ForeignKey(
                        name: "FK_AttemptQuestionOptions_AttemptQuestions_AttemptId_QuestionId",
                        columns: x => new { x.AttemptId, x.QuestionId },
                        principalTable: "AttemptQuestions",
                        principalColumns: new[] { "AttemptId", "QuestionId" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AttemptQuestionOptions_Options_OptionId",
                        column: x => x.OptionId,
                        principalTable: "Options",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_DiplomaId_Status_IsDeleted",
                table: "Quizzes",
                columns: new[] { "DiplomaId", "Status", "IsDeleted" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quizzes_DateRange",
                table: "Quizzes",
                sql: "[EndDate] > [StartDate]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quizzes_DurationMinutes",
                table: "Quizzes",
                sql: "[DurationMinutes] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quizzes_MaxAttempts",
                table: "Quizzes",
                sql: "[MaxAttempts] IS NULL OR [MaxAttempts] > 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quizzes_PassScore",
                table: "Quizzes",
                sql: "[PassScore] >= 0 AND [PassScore] <= 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Quizzes_Status",
                table: "Quizzes",
                sql: "[Status] IN ('draft', 'published')");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_QuizId_Status_Deadline",
                table: "QuizAttempts",
                columns: new[] { "QuizId", "Status", "Deadline" });

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_Status_Deadline",
                table: "QuizAttempts",
                columns: new[] { "Status", "Deadline" });

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_StudentId",
                table: "QuizAttempts",
                column: "StudentId",
                unique: true,
                filter: "[Status] = 'in_progress' AND [IsDeleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_StudentId_QuizId",
                table: "QuizAttempts",
                columns: new[] { "StudentId", "QuizId" });

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_StudentId_SubmittedAt",
                table: "QuizAttempts",
                columns: new[] { "StudentId", "SubmittedAt" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_CurrentQuestionIndex",
                table: "QuizAttempts",
                sql: "[CurrentQuestionIndex] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_Deadline",
                table: "QuizAttempts",
                sql: "[Deadline] > [StartTime]");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_Finalization",
                table: "QuizAttempts",
                sql: "\r\n(\r\n    [Status] = 'in_progress'\r\n    AND [SubmittedAt] IS NULL\r\n    AND [Score] IS NULL\r\n    AND [Passed] IS NULL\r\n)\r\nOR\r\n(\r\n    [Status] IN ('submitted', 'timed_out')\r\n    AND [SubmittedAt] IS NOT NULL\r\n    AND [Score] IS NOT NULL\r\n    AND [Passed] IS NOT NULL\r\n)\r\n");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_NavigationVersion",
                table: "QuizAttempts",
                sql: "[NavigationVersion] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_PassScoreSnapshot",
                table: "QuizAttempts",
                sql: "[PassScoreSnapshot] >= 0 AND [PassScoreSnapshot] <= 100");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_Score",
                table: "QuizAttempts",
                sql: "[Score] IS NULL OR ([Score] >= 0 AND [Score] <= 100)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_QuizAttempts_Status",
                table: "QuizAttempts",
                sql: "[Status] IN ('in_progress', 'submitted', 'timed_out')");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_AttemptId_QuestionId_SelectedOptionId",
                table: "AttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId", "SelectedOptionId" });

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestionOptions_AttemptId_QuestionId",
                table: "AttemptQuestionOptions",
                columns: new[] { "AttemptId", "QuestionId" },
                unique: true,
                filter: "[IsCorrect] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestionOptions_AttemptId_QuestionId_OrderIndex",
                table: "AttemptQuestionOptions",
                columns: new[] { "AttemptId", "QuestionId", "OrderIndex" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestionOptions_OptionId",
                table: "AttemptQuestionOptions",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestions_AttemptId_OrderIndex",
                table: "AttemptQuestions",
                columns: new[] { "AttemptId", "OrderIndex" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AttemptQuestions_QuestionId",
                table: "AttemptQuestions",
                column: "QuestionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestionOptions_AttemptId_QuestionId_SelectedOptionId",
                table: "AttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId", "SelectedOptionId" },
                principalTable: "AttemptQuestionOptions",
                principalColumns: new[] { "AttemptId", "QuestionId", "OptionId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptAnswers",
                columns: new[] { "AttemptId", "QuestionId" },
                principalTable: "AttemptQuestions",
                principalColumns: new[] { "AttemptId", "QuestionId" },
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_QuizAttempts_AttemptId",
                table: "AttemptAnswers",
                column: "AttemptId",
                principalTable: "QuizAttempts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_AspNetUsers_StudentId",
                table: "Enrollments",
                column: "StudentId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Enrollments_Diplomas_DiplomaId",
                table: "Enrollments",
                column: "DiplomaId",
                principalTable: "Diplomas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Quizzes_Diplomas_DiplomaId",
                table: "Quizzes",
                column: "DiplomaId",
                principalTable: "Diplomas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestionOptions_AttemptId_QuestionId_SelectedOptionId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_AttemptQuestions_AttemptId_QuestionId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_AttemptAnswers_QuizAttempts_AttemptId",
                table: "AttemptAnswers");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_AspNetUsers_StudentId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Enrollments_Diplomas_DiplomaId",
                table: "Enrollments");

            migrationBuilder.DropForeignKey(
                name: "FK_Quizzes_Diplomas_DiplomaId",
                table: "Quizzes");

            migrationBuilder.DropTable(
                name: "AttemptQuestionOptions");

            migrationBuilder.DropTable(
                name: "AttemptQuestions");

            migrationBuilder.DropIndex(
                name: "IX_Quizzes_DiplomaId_Status_IsDeleted",
                table: "Quizzes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quizzes_DateRange",
                table: "Quizzes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quizzes_DurationMinutes",
                table: "Quizzes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quizzes_MaxAttempts",
                table: "Quizzes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quizzes_PassScore",
                table: "Quizzes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Quizzes_Status",
                table: "Quizzes");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_QuizId_Status_Deadline",
                table: "QuizAttempts");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_Status_Deadline",
                table: "QuizAttempts");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_StudentId",
                table: "QuizAttempts");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_StudentId_QuizId",
                table: "QuizAttempts");

            migrationBuilder.DropIndex(
                name: "IX_QuizAttempts_StudentId_SubmittedAt",
                table: "QuizAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_CurrentQuestionIndex",
                table: "QuizAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_Deadline",
                table: "QuizAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_Finalization",
                table: "QuizAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_NavigationVersion",
                table: "QuizAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_PassScoreSnapshot",
                table: "QuizAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_Score",
                table: "QuizAttempts");

            migrationBuilder.DropCheckConstraint(
                name: "CK_QuizAttempts_Status",
                table: "QuizAttempts");

            migrationBuilder.DropIndex(
                name: "IX_AttemptAnswers_AttemptId_QuestionId_SelectedOptionId",
                table: "AttemptAnswers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Enrollments",
                table: "Enrollments");

            migrationBuilder.DropColumn(
                name: "DurationMinutes",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "PublishedAt",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Quizzes");

            migrationBuilder.DropColumn(
                name: "CurrentQuestionIndex",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "Deadline",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "NavigationVersion",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "PassScoreSnapshot",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "Passed",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "QuizTitleSnapshot",
                table: "QuizAttempts");

            migrationBuilder.DropColumn(
                name: "IsCorrect",
                table: "AttemptAnswers");

            migrationBuilder.RenameTable(
                name: "Enrollments",
                newName: "DiplomaEnrollments");

            migrationBuilder.RenameColumn(
                name: "StartTime",
                table: "QuizAttempts",
                newName: "StartedAt");

            migrationBuilder.RenameColumn(
                name: "Text",
                table: "Questions",
                newName: "QuestionText");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_StudentId_DiplomaId",
                table: "DiplomaEnrollments",
                newName: "IX_DiplomaEnrollments_StudentId_DiplomaId");

            migrationBuilder.RenameIndex(
                name: "IX_Enrollments_DiplomaId",
                table: "DiplomaEnrollments",
                newName: "IX_DiplomaEnrollments_DiplomaId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Quizzes",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldDefaultValue: "draft");

            migrationBuilder.AlterColumn<int>(
                name: "PassScore",
                table: "Quizzes",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldDefaultValue: 60.00m);

            migrationBuilder.AddColumn<TimeSpan>(
                name: "Duration",
                table: "Quizzes",
                type: "time",
                nullable: false,
                defaultValue: new TimeSpan(0, 0, 0, 0, 0));

            migrationBuilder.AlterColumn<DateTime>(
                name: "SubmittedAt",
                table: "QuizAttempts",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "QuizAttempts",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldDefaultValue: "in_progress");

            migrationBuilder.AlterColumn<decimal>(
                name: "Score",
                table: "QuizAttempts",
                type: "decimal(5,2)",
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "decimal(5,2)",
                oldPrecision: 5,
                oldScale: 2,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsPassed",
                table: "QuizAttempts",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DiplomaEnrollments",
                table: "DiplomaEnrollments",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AttemptResults",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AttemptId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    QuestionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CorrectAnswerOptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    StudentAnswerOptionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttemptResults", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttemptResults_Options_CorrectAnswerOptionId",
                        column: x => x.CorrectAnswerOptionId,
                        principalTable: "Options",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttemptResults_Options_StudentAnswerOptionId",
                        column: x => x.StudentAnswerOptionId,
                        principalTable: "Options",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttemptResults_Questions_QuestionId",
                        column: x => x.QuestionId,
                        principalTable: "Questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AttemptResults_QuizAttempts_AttemptId",
                        column: x => x.AttemptId,
                        principalTable: "QuizAttempts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Quizzes_DiplomaId",
                table: "Quizzes",
                column: "DiplomaId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_QuizId",
                table: "QuizAttempts",
                column: "QuizId");

            migrationBuilder.CreateIndex(
                name: "IX_QuizAttempts_StudentId",
                table: "QuizAttempts",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_QuestionId",
                table: "AttemptAnswers",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptAnswers_SelectedOptionId",
                table: "AttemptAnswers",
                column: "SelectedOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptResults_AttemptId",
                table: "AttemptResults",
                column: "AttemptId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptResults_CorrectAnswerOptionId",
                table: "AttemptResults",
                column: "CorrectAnswerOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptResults_QuestionId",
                table: "AttemptResults",
                column: "QuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_AttemptResults_StudentAnswerOptionId",
                table: "AttemptResults",
                column: "StudentAnswerOptionId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_Options_SelectedOptionId",
                table: "AttemptAnswers",
                column: "SelectedOptionId",
                principalTable: "Options",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_Questions_QuestionId",
                table: "AttemptAnswers",
                column: "QuestionId",
                principalTable: "Questions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_AttemptAnswers_QuizAttempts_AttemptId",
                table: "AttemptAnswers",
                column: "AttemptId",
                principalTable: "QuizAttempts",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DiplomaEnrollments_AspNetUsers_StudentId",
                table: "DiplomaEnrollments",
                column: "StudentId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DiplomaEnrollments_Diplomas_DiplomaId",
                table: "DiplomaEnrollments",
                column: "DiplomaId",
                principalTable: "Diplomas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Quizzes_Diplomas_DiplomaId",
                table: "Quizzes",
                column: "DiplomaId",
                principalTable: "Diplomas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
