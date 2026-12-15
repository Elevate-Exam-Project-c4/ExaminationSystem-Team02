using exam_system.Common.Abstractions;
using exam_system.Common.Behaviors;
using exam_system.Common.Extensions;
using exam_system.Features.Identity.RateLimit;
using exam_system.Features.Quizzes.AdminQuizReadiness.Services;
using exam_system.Infrastructure.Caching;
using exam_system.Infrastructure.Email;
using exam_system.Infrastructure.Security;
using exam_system.Infrastructure.AdminSeeding;
using exam_system.Persistence;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.CookiePolicy;
using System.Reflection;
using System.Threading.RateLimiting;
using Microsoft.Extensions.DependencyInjection.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddPersistenceServices(builder.Configuration);
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration =
        builder.Configuration.GetConnectionString("Redis");

    options.InstanceName = "ExamSystem:";
});
builder.Services.AddScoped<ICacheService, RedisCacheService>();

builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ITransactionContext, TransactionContext>();
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(SaveChangesBehavior<,>));
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
// Options validation runs from the root options provider, so this stateless validator
// must not have the scoped lifetime used by assembly scanning by default.
builder.Services.Replace(
    ServiceDescriptor.Singleton<IValidator<AdminSeedingOptions>, AdminSeedingConfigurationValidator>());
builder.Services.AddScoped<QuizReadinessSnapshotReader>();
builder.Services.AddSingleton<QuizReadinessValidator>();

// Email sender service
builder.Services.AddTransient<IEmailService, EmailService>();

// Otp services
builder.Services.AddSingleton<IOtpHasher, OtpHasher>();
builder.Services.AddScoped<IEmailOtpVerificationService, EmailOtpVerificationService>();

// options pattern
builder.Services.AddOptions<OtpOptions>()
    .BindConfiguration(OtpOptions.OtpSection)
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddOptions<EmailOptions>()
    .BindConfiguration(EmailOptions.EmailSection)
    .ValidateDataAnnotations()
    .ValidateOnStart();

// configure Cookies over application
builder.Services.AddCookiePolicy(options =>
{
    options.HttpOnly = HttpOnlyPolicy.Always;
    options.Secure = CookieSecurePolicy.Always;
    options.MinimumSameSitePolicy = SameSiteMode.Strict;
});


// configure rate limiting
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy(RateLimitPolicyNames.Auth, context =>
    {
        return RateLimitPartition.GetSlidingWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new SlidingWindowRateLimiterOptions()
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                SegmentsPerWindow = 6
            });
    });
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
await app.ApplyMigration();

app.UseHttpsRedirection();
app.UseCookiePolicy();
app.UseRouting();

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();



app.MapControllers();

app.Run();
