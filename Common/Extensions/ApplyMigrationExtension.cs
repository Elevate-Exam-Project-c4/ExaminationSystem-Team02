using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Common.Extensions
{
    public static class ApplyMigrationExtension
    {
        public static async Task ApplyMigration(this WebApplication app)
        {
            var seedDemoData = app.Environment.IsDevelopment()
                && app.Configuration.GetValue<bool>("DemoData:Enabled");
            var demoPassword = seedDemoData ? app.Configuration["DemoData:Password"] : null;
            if (seedDemoData && string.IsNullOrWhiteSpace(demoPassword))
                throw new InvalidOperationException("DemoData:Password is required when demo seeding is enabled.");

            using var scope = app.Services.CreateScope();
            // Resolving the seeder validates its injected admin options before database changes.
            var seeder = scope.ServiceProvider.GetRequiredService<AppDbContextSeed>();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Never automatically replay the canonical chain over a database
            // initialized by an incompatible migration history.
            var known = dbContext.Database.GetMigrations().ToArray();
            var applied = (await dbContext.Database.GetAppliedMigrationsAsync()).ToArray();

            if (!applied.SequenceEqual(known.Take(applied.Length)))
            {
                throw new InvalidOperationException(
                    "The database migration history differs from the canonical Team 02 chain. " +
                    "Back up the database and reconcile its schema/history before migrating.");
            }

            if (await dbContext.Database.CanConnectAsync())
            {
                if (applied.Length == 0)
                {
                    var existingTables = await dbContext.Database.SqlQueryRaw<int>(
                        """
                        SELECT CASE WHEN OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NOT NULL
                                      OR OBJECT_ID(N'dbo.Quizzes', N'U') IS NOT NULL
                                      OR OBJECT_ID(N'dbo.Diplomas', N'U') IS NOT NULL
                                    THEN 1 ELSE 0 END AS [Value]
                        """).SingleAsync();

                    if (existingTables != 0)
                        throw new InvalidOperationException(
                            "Existing application tables have no canonical migration history. " +
                            "Back up and reconcile the database before migrating.");
                }

                if (applied.Contains("20261204122805_AddUniqueQuestionOptionOrderIndex"))
                {
                    // An older revision recorded this migration with an empty Up().
                    // EF will not replay it just because its original source was restored.
                    var incompleteSchema = await dbContext.Database.SqlQueryRaw<int>(
                        """
                        SELECT CASE WHEN OBJECT_ID(N'dbo.OtpCodes', N'U') IS NULL
                                      OR COL_LENGTH(N'dbo.AspNetUsers', N'Status') IS NULL
                                      OR COL_LENGTH(N'dbo.AspNetUsers', N'IsDeleted') IS NULL
                                      OR COL_LENGTH(N'dbo.QuizQuestions', N'Id') IS NULL
                                      OR COL_LENGTH(N'dbo.QuestionOptions', N'Id') IS NULL
                                      OR COL_LENGTH(N'dbo.AttemptAnswers', N'SelectedAnswerOpationId') IS NULL
                                      OR NOT EXISTS (
                                          SELECT 1 FROM sys.indexes
                                          WHERE object_id = OBJECT_ID(N'dbo.QuestionOptions')
                                            AND name = N'IX_QuestionOptions_QuestionId_OrderIndex'
                                            AND is_unique = 1 AND has_filter = 1)
                                    THEN 1 ELSE 0 END AS [Value]
                        """).SingleAsync();

                    if (incompleteSchema != 0)
                        throw new InvalidOperationException(
                            "A previously applied migration is missing required schema changes. " +
                            "Back up and reconcile the database before migrating.");
                }
            }

            await dbContext.Database.MigrateAsync();
            await seeder.SeedAsync();

            if (seedDemoData)
                await seeder.SeedDemoDataAsync(demoPassword!);
        }
    }
}
