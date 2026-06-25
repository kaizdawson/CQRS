using Microsoft.EntityFrameworkCore;
using StudentManagement.Domain.CourseGradeTemplates;
using StudentManagement.Domain.Courses;
using StudentManagement.Domain.Departments;
using StudentManagement.Domain.Enrollments;
using StudentManagement.Domain.Grades;
using StudentManagement.Domain.Rooms;
using StudentManagement.Domain.Semesters;
using StudentManagement.Domain.Students;


namespace StudentManagement.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Semester> Semesters => Set<Semester>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Grade> Grades => Set<Grade>();

    public DbSet<CourseGradeTemplate> CourseGradeTemplates => Set<CourseGradeTemplate>();
    public DbSet<GradeComponent> GradeComponents => Set<GradeComponent>();

    public DbSet<Room> Rooms => Set<Room>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}