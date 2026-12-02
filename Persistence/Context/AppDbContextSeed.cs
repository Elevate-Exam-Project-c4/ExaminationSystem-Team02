using exam_system.Common.Enums.User;
using exam_system.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Persistence.Context;

public class AppDbContextSeed(RoleManager<ApplicationRole> roleManager)
{
    public async Task SeedAsync()
    {
        await SeedRolesAsync();
    }
    private async Task SeedRolesAsync()
    {
        var roles = Enum.GetValues<UserTypes>();

        foreach (var role in roles)
        {
            var roleName = role.ToString();

            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            var result = await roleManager.CreateAsync(
                new ApplicationRole { Name = roleName });

            EnsureSucceeded(result);
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
            return;

        var errors = string.Join(
            ", ",
            result.Errors.Select(error => error.Description));

        throw new InvalidOperationException(
            $"Identity seeding failed: {errors}");
    }
}
