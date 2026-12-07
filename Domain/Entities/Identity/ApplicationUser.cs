using exam_system.Common.Enums.Account;
using exam_system.Common.Enums.User;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Domain.Entities.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
        public string FullName { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public UserTypes UserType { get; set; } = UserTypes.Student;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<DiplomaEnrollment> StudentDiplomaEnrollments { get; set; } = new HashSet<DiplomaEnrollment>();

        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new HashSet<QuizAttempt>();

        public AccountStatus Status { get; set; } = AccountStatus.Pending;
        public new bool EmailConfirmed => Status == AccountStatus.Active;

        public DateTime? LastActivityAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }

        public static ApplicationUser Create(string fullName, string email, UserTypes type, AccountStatus status)
        {
            return new ApplicationUser
            {
                FullName = fullName,
                Email = email,
                UserName = email,
                UserType = type,
                Status = status
            };
        }
    }


}
