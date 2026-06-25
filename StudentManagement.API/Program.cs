using StudentManagement.Infrastructure;
using StudentManagement.Infrastructure.ReadStore;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Infrastructure.Persistence;
using StudentManagement.Application;
using StudentManagement.API.Middlewares;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .SelectMany(x => x.Value!.Errors)
            .Select(x => string.IsNullOrWhiteSpace(x.ErrorMessage)
                ? "Invalid request format"
                : x.ErrorMessage)
            .ToList();

        var result = new
        {
            succeeded = false,
            error = string.Join(" | ", errors)
        };

        return new BadRequestObjectResult(result);
    };
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app. UseMiddleware<ExceptionMiddleware>();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var dbContext = services.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();

    var mongoIndexInitializer = services.GetRequiredService<MongoIndexInitializer>();
    await mongoIndexInitializer.InitializeAsync();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();