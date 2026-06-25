using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Domain.Grades;

namespace StudentManagement.Infrastructure.Persistence.Configurations;

public class GradeConfiguration : IEntityTypeConfiguration<Grade>
{
    public void Configure(EntityTypeBuilder<Grade> builder)
    {
        builder.ToTable("grades");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EnrollmentId)
            .IsRequired();

        builder.Property(x => x.FinalScore)
            .HasPrecision(4, 2)
            .IsRequired();

        builder.Property(x => x.IsFinalized)
            .IsRequired();

        builder.Property(x => x.GradedAt)
            .IsRequired(false);

        builder.Property(x => x.GradedBy)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => x.EnrollmentId)
            .IsUnique();

        builder.HasOne(x => x.Enrollment)
            .WithOne(x => x.Grade)
            .HasForeignKey<Grade>(x => x.EnrollmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.Components)
            .WithOne(x => x.Grade)
            .HasForeignKey(x => x.GradeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.DomainEvents);
    }
}