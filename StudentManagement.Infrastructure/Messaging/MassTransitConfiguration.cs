using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentManagement.Infrastructure.Projections;

namespace StudentManagement.Infrastructure.Messaging;

public static class MassTransitConfiguration
{
    public static IServiceCollection AddMassTransitWithRabbitMq(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.AddConsumers(typeof(StudentCreatedProjection).Assembly);

            x.UsingRabbitMq((context, cfg) =>
            {
                var host = configuration["RabbitMqSettings:Host"] ?? "localhost";
                var virtualHost = configuration["RabbitMqSettings:VirtualHost"] ?? "/";
                var username = configuration["RabbitMqSettings:Username"] ?? "guest";
                var password = configuration["RabbitMqSettings:Password"] ?? "guest";

                cfg.Host(host, virtualHost, h =>
                {
                    h.Username(username);
                    h.Password(password);
                });

                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}