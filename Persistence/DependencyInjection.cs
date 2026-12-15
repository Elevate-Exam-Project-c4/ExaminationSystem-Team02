using exam_system.Common.Abstractions;
using exam_system.Common.Constants;
using exam_system.Domain.Entities.Identity;
using exam_system.Features.Quizzes.Shared;
using exam_system.Features.Identity.Login.Options;
using exam_system.Infrastructure.Jwt;
using exam_system.Persistence.Context;
using exam_system.Persistence.DataAccess;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using exam_system.Infrastructure.AdminSeeding;
using FluentValidation;

namespace exam_system.Persistence;

public static class DependencyInjection
{


    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<AppDbContextSeed>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IAttemptFinalizer, AttemptFinalizer>();

        // Login Options
        services.AddOptions<LoginOptions>()
            .BindConfiguration(LoginOptions.LoginSection)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        //Identity configuration
        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.Password.RequiredLength = WebApplicationConstants.PasswordMinimumLength;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireDigit = true;
            options.User.RequireUniqueEmail = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredUniqueChars = 1;
            
        })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddUserStore<UserStore<ApplicationUser, ApplicationRole, AppDbContext, Guid>>()
            .AddRoleStore<RoleStore<ApplicationRole, AppDbContext, Guid>>();

        services.AddOptions<IdentityOptions>()
            .Configure<IOptions<LoginOptions>>((options, LoginOptions) =>
            {
                var login = LoginOptions.Value;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(login.LockedoutDurationInMinutes);
                options.Lockout.MaxFailedAccessAttempts = login.MaxFailedLoginAttempts;
            });

        // Jwt configuration
        services.AddSingleton<IJwtService, JwtService>();
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.JwtSection)
            .Validate(o => !string.IsNullOrWhiteSpace(o.Key) && Encoding.UTF8.GetByteCount(o.Key) >= 32,
                "A JWT signing key of at least 32 UTF-8 bytes is required. Configure Jwt__Key securely.")
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((options, jwtOptions) =>
            {
                var jwt = jwtOptions.Value;
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwt.Issuer,
                    ValidAudience = jwt.Audience,

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwt.Key)),

                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = "role"
                };
            });

        services.AddOptions<AdminSeedingOptions>()
            .BindConfiguration(AdminSeedingOptions.AdminSection)
            .Validate<IValidator<AdminSeedingOptions>>((options, validator) =>
            {
                var result = validator.Validate(options);
                if (!result.IsValid)
                {
                    var errors = result.Errors
                        .Select(error => $"{error.PropertyName}: {error.ErrorMessage}");

                    throw new OptionsValidationException(
                        AdminSeedingOptions.AdminSection,
                        typeof(AdminSeedingOptions),
                        errors);
                }

                return true;
            });
        
        return services;
    }
}
