using exam_system.Domain.Entities.Diplomas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class DiplomaConfiguration : IEntityTypeConfiguration<Diploma>
{
    public void Configure(EntityTypeBuilder<Diploma> builder)
    {
        builder.ToTable("Diplomas");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.Title)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(d => d.Description)
               .HasMaxLength(1000);


        builder.Property(d => d.IsDeleted)
               .HasDefaultValue(false);

        builder.HasMany(d => d.Quizzes)
               .WithOne(q => q.Diploma)
               .HasForeignKey(q => q.DiplomaId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(d => d.StudentDiplomaEnrollments)
               .WithOne(e => e.Diploma)
               .HasForeignKey(e => e.DiplomaId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(d => !d.IsDeleted);
    }
}
