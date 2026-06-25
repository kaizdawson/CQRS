using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;
using StudentManagement.Infrastructure.Persistence;
using StudentManagement.Infrastructure.Persistence.Repositories;
using StudentManagement.Infrastructure.ReadStore;
using StudentManagement.Infrastructure.Messaging;
using StudentManagement.Infrastructure.ReadStore.Queries;
using StudentManagement.Application.Common.Interfaces.ReadStore;
using StudentManagement.Application.Common.Interfaces.Persistence;

namespace StudentManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("WriteDb")));

        services.AddSingleton<IMongoClient>(_ =>
            new MongoClient(configuration.GetConnectionString("MongoDb")));


        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ISemesterRepository, SemesterRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<IGradeRepository, GradeRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<MongoReadDbContext>();
        services.AddScoped<MongoIndexInitializer>();

        services.AddScoped<IStudentReadRepository, StudentReadRepository>();
        services.AddScoped<IDepartmentReadRepository, DepartmentReadRepository>();
        services.AddScoped<ICourseReadRepository, CourseReadRepository>();
        services.AddScoped<IEnrollmentReadRepository, EnrollmentReadRepository>();
        services.AddScoped<IRoomReadRepository, RoomReadRepository>();
        services.AddScoped<ISemesterReadRepository, SemesterReadRepository>();

        services.AddMassTransitWithRabbitMq(configuration);
        return services;
    }
}