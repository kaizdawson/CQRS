using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentManagement.Domain.Semesters;

namespace StudentManagement.Infrastructure.Persistence.Configurations;

public class SemesterConfiguration : IEntityTypeConfiguration<Semester>
{
    public void Configure(EntityTypeBuilder<Semester> builder)
    {
        builder.ToTable("semesters");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Year)
            .IsRequired();

        builder.Property(x => x.TermNumber)
            .IsRequired();

        builder.Property(x => x.AcademicYear)
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(x => x.IsLocked)
            .IsRequired();

        builder.Property(x => x.CreatedBy)
            .HasMaxLength(100)
            .IsRequired();

        builder.HasIndex(x => new { x.Year, x.TermNumber })
            .IsUnique();

        builder.Ignore(x => x.DomainEvents);
    }
}