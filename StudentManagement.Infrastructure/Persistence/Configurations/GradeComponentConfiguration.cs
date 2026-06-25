using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Domain.Grades;

namespace StudentManagement.Infrastructure.Persistence.Configurations;

public class GradeComponentConfiguration : IEntityTypeConfiguration<GradeComponent>
{
    public void Configure(EntityTypeBuilder<GradeComponent> builder)
    {
        builder.ToTable("GradeComponents");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.GradeId)
            .IsRequired();

        builder.Property(x => x.CourseGradeTemplateId)
            .IsRequired();

        builder.Property(x => x.ComponentCode)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.ComponentName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Weight)
            .HasPrecision(6, 4)
            .IsRequired();

        builder.Property(x => x.Score)
            .HasPrecision(4, 2)
            .IsRequired(false);

        builder.Property(x => x.DisplayOrder)
            .IsRequired();

        builder.Property(x => x.IsRequired)
            .IsRequired();

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => new { x.GradeId, x.ComponentCode })
            .IsUnique();

        builder.HasOne(x => x.Grade)
            .WithMany(x => x.Components)
            .HasForeignKey(x => x.GradeId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.CourseGradeTemplate)
            .WithMany()
            .HasForeignKey(x => x.CourseGradeTemplateId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.DomainEvents);
    }
}