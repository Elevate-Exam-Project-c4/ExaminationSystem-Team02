using exam_system.Common.Abstractions;
using exam_system.Common.Behaviors;
using exam_system.Common.Extensions;
using exam_system.Infrastructure.Email;
using exam_system.Infrastructure.Security;
using exam_system.Persistence;
using exam_system.Features.Quizzes.AdminQuizReadiness.Services;
using FluentValidation;
using MediatR;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddPersistenceServices(builder.Configuration);

builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ITransactionContext, TransactionContext>();
builder.Services.AddMediatR(Assembly.GetExecutingAssembly());
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(TransactionBehavior<,>));
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(SaveChangesBehavior<,>));
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
await app.ApplyMigration();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
