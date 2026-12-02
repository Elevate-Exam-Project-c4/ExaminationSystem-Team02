using exam_system.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace exam_system.Common.Extensions
{
    public static class ApplyMigrationExtension
    {
        public static async Task ApplyMigration(this WebApplication app)
        {


            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.MigrateAsync();
            var seeder = scope.ServiceProvider
                    .GetRequiredService<AppDbContextSeed>();
            await seeder.SeedAsync();


        }
    }
}
