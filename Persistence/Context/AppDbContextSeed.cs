using Bogus;
using exam_system.Common.Enums.Account;
using exam_system.Common.Enums.Quiz;
using exam_system.Common.Enums.User;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Entities.Options;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Infrastructure.AdminSeeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace exam_system.Persistence.Context;

public class AppDbContextSeed(
    AppDbContext dbContext,
    RoleManager<ApplicationRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IOptions<AdminSeedingOptions> adminSeedingOptions)
{
    private readonly AdminSeedingOptions _adminOptions = adminSeedingOptions.Value;

    public async Task SeedAsync()
    {
        await SeedRolesAsync();
        await SeedAdminAsync();
    }

    public async Task SeedDemoDataAsync(string demoPassword)
    {
        if (string.IsNullOrWhiteSpace(demoPassword))
            throw new InvalidOperationException("DemoData:Password is required when demo seeding is enabled.");

        // Keep the demo catalog, students and enrollments atomic.
        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        // Seed only an empty catalog in an explicitly enabled development database.
        if (await dbContext.Diplomas.AnyAsync())
            return;

        var faker = new Faker("en");
        var students = await SeedStudentsAsync(faker, demoPassword);
        var diplomas = CreateDiplomas(faker);
        var quizzes = CreateQuizzes(diplomas, faker);
        var questions = CreateQuestions(faker);
        LinkQuestionsToQuizzes(quizzes, questions);

        dbContext.Diplomas.AddRange(diplomas);
        dbContext.Quizzes.AddRange(quizzes);
        dbContext.Questions.AddRange(questions);
        await dbContext.SaveChangesAsync();

        var enrollments = students.Select((student, index) => new DiplomaEnrollment
        {
            StudentId = student.Id,
            DiplomaId = diplomas[index % diplomas.Count].Id,
            EnrolledAt = DateTime.UtcNow.AddDays(-faker.Random.Int(1, 180))
        });
        dbContext.DiplomaEnrollments.AddRange(enrollments);
        await dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    private async Task SeedAdminAsync()
    {
        var email = _adminOptions.Email.Trim();
        var admin = await userManager.FindByEmailAsync(email);

        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Id = Guid.CreateVersion7(),
                FullName = _adminOptions.FullName,
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                UserType = UserTypes.Admin,
                Status = AccountStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            EnsureSucceeded(await userManager.CreateAsync(admin, _adminOptions.Password));
        }
        else if (admin.UserType != UserTypes.Admin)
        {
            throw new InvalidOperationException(
                $"The configured admin email '{email}' belongs to a non-admin account. " +
                "Use a different email or resolve the account explicitly.");
        }

        if (!await userManager.IsInRoleAsync(admin, UserTypes.Admin.ToString()))
            EnsureSucceeded(await userManager.AddToRoleAsync(admin, UserTypes.Admin.ToString()));
    }

    private async Task<List<ApplicationUser>> SeedStudentsAsync(Faker faker, string demoPassword)
    {
        var students = new List<ApplicationUser>();
        for (var index = 1; index <= 12; index++)
        {
            var email = $"student{index:00}@example.com";
            var existing = await userManager.FindByEmailAsync(email);
            if (existing is not null)
            {
                if (existing.IsDeleted || existing.UserType != UserTypes.Student ||
                    existing.Status != AccountStatus.Active || !existing.EmailConfirmed ||
                    !await userManager.IsInRoleAsync(existing, UserTypes.Student.ToString()))
                    throw new InvalidOperationException("A demo student email conflicts with an ineligible existing account.");

                students.Add(existing);
                continue;
            }

            var student = new ApplicationUser
            {
                Id = Guid.CreateVersion7(),
                FullName = faker.Name.FullName(),
                Email = email,
                UserName = email,
                EmailConfirmed = true,
                UserType = UserTypes.Student,
                Status = AccountStatus.Active,
                CreatedAt = DateTime.UtcNow.AddDays(-faker.Random.Int(1, 365))
            };

            var result = await userManager.CreateAsync(student, demoPassword);
            EnsureSucceeded(result);
            EnsureSucceeded(await userManager.AddToRoleAsync(student, UserTypes.Student.ToString()));
            students.Add(student);
        }

        return students;
    }

    private static List<Diploma> CreateDiplomas(Faker faker) =>
    [
        new() { Title = "Full-Stack Web Development", Description = faker.Lorem.Paragraph() },
        new() { Title = "Data Science and Analytics", Description = faker.Lorem.Paragraph() },
        new() { Title = "Cloud and DevOps Engineering", Description = faker.Lorem.Paragraph() }
    ];

    private static List<Quiz> CreateQuizzes(IReadOnlyList<Diploma> diplomas, Faker faker)
    {
        var quizzes = new List<Quiz>();
        foreach (var diploma in diplomas)
        {
            for (var index = 1; index <= 2; index++)
            {
                var start = DateTimeOffset.UtcNow.AddDays(-1);
                quizzes.Add(new Quiz
                {
                    Title = $"{diploma.Title} - Assessment {index}",
                    Instructions = faker.Lorem.Sentence(),
                    StartDate = start,
                    EndDate = start.AddMonths(6),
                    DurationMinutes = 30,
                    PassScore = 60m,
                    MaxAttempts = 3,
                    Status = QuizStatus.Published,
                    PublishedAt = DateTime.UtcNow,
                    Diploma = diploma
                });
            }
        }

        return quizzes;
    }

    private static List<Question> CreateQuestions(Faker faker)
    {
        var questions = new List<Question>();
        for (var index = 0; index < 18; index++)
        {
            var correctAnswer = faker.Hacker.Phrase();
            var correctIndex = faker.Random.Int(0, 3);
            var options = Enumerable.Range(0, 4)
                .Select(order => new Option
                {
                    Text = $"{order + 1}. {(order == correctIndex ? correctAnswer : faker.Hacker.Phrase())}"
                })
                .ToList();

            var question = new Question
            {
                QuestionText = $"{faker.Hacker.Phrase()}?",
                Explanation = faker.Lorem.Sentence()
            };
            for (var order = 0; order < options.Count; order++)
            {
                question.QuestionOptions.Add(new QuestionOption
                {
                    Option = options[order],
                    IsCorrect = order == correctIndex,
                    OrderIndex = order
                });
            }
            questions.Add(question);
        }
        return questions;
    }

    private static void LinkQuestionsToQuizzes(
        IReadOnlyList<Quiz> quizzes,
        IReadOnlyList<Question> questions)
    {
        for (var quizIndex = 0; quizIndex < quizzes.Count; quizIndex++)
        {
            for (var questionIndex = 0; questionIndex < 5; questionIndex++)
            {
                quizzes[quizIndex].QuizQuestions.Add(new QuizQuestion
                {
                    Question = questions[(quizIndex * 3 + questionIndex) % questions.Count],
                    OrderIndex = questionIndex
                });
            }
        }
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in Enum.GetValues<UserTypes>())
        {
            var roleName = role.ToString();
            if (await roleManager.RoleExistsAsync(roleName))
                continue;

            EnsureSucceeded(await roleManager.CreateAsync(new ApplicationRole { Name = roleName }));
        }
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (result.Succeeded)
            return;

        var errors = string.Join(", ", result.Errors.Select(error => error.Description));
        throw new InvalidOperationException($"Identity seeding failed: {errors}");
    }
}
