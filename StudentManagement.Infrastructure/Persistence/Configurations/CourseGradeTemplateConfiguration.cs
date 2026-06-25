using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Domain;
using StudentManagement.Domain.CourseGradeTemplates;

namespace StudentManagement.Infrastructure.Persistence.Configurations;

public class CourseGradeTemplateConfiguration : IEntityTypeConfiguration<CourseGradeTemplate>
{
    public void Configure(EntityTypeBuilder<CourseGradeTemplate> builder)
    {
        builder.ToTable("CourseGradeTemplates");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.CourseId)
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

        builder.Property(x => x.DisplayOrder)
            .IsRequired();

        builder.Property(x => x.IsRequired)
            .IsRequired();

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => new { x.CourseId, x.ComponentCode })
            .IsUnique();

        builder.HasOne(x => x.Course)
            .WithMany(x => x.GradeTemplates)
            .HasForeignKey(x => x.CourseId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.DomainEvents);
    }
}