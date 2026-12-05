using exam_system.Domain.Entities.Diplomas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class DiplomaEnrollmentConfiguration : IEntityTypeConfiguration<DiplomaEnrollment>
{
    public void Configure(EntityTypeBuilder<DiplomaEnrollment> builder)
    {
        builder.ToTable("Enrollments");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EnrolledAt)
               .HasColumnType("datetime2")
               .IsRequired();

        builder.Property(e => e.IsDeleted)
               .HasDefaultValue(false);

        builder.HasOne(e => e.Student)
               .WithMany(u => u.StudentDiplomaEnrollments)
               .HasForeignKey(e => e.StudentId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(e => e.Diploma)
               .WithMany(d => d.StudentDiplomaEnrollments)
               .HasForeignKey(e => e.DiplomaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new
        {
            e.StudentId,
            e.DiplomaId
        })
        .IsUnique()
        .HasFilter("[IsDeleted] = 0");

        builder.HasQueryFilter(e => !e.IsDeleted);
    }
}
