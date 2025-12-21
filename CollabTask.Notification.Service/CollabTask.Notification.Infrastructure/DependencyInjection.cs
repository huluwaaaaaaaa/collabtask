using CollabTask.Notification.Domain.Interfaces;
using CollabTask.Notification.Infrastructure.Data;
using CollabTask.Notification.Infrastructure.Repositories;
using CollabTask.Notification.Infrastructure.Consumers;
using CollabTask.Shared.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MassTransit;

namespace CollabTask.Notification.Infrastructure;

/// <summary>
/// 依赖注入配置
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // 数据库配置 - 使用优化的连接字符串（包含连接池配置）
        var connectionString = DatabaseConfiguration.GetOptimizedConnectionString(configuration);
        services.AddDbContext<NotificationDbContext>(options =>
            options.UseSqlServer(
                connectionString,
                sqlOptions =>
                {
                    sqlOptions.MigrationsAssembly(typeof(DependencyInjection).Assembly.FullName);
                    sqlOptions.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30),
                        errorNumbersToAdd: null);
                    sqlOptions.CommandTimeout(30);
                }),
            ServiceLifetime.Scoped);

        // 仓储注册
        services.AddScoped<INotificationRepository, NotificationRepository>();

        // 配置MassTransit和RabbitMQ
        var rabbitMqHost = configuration["RabbitMQ:Host"] ?? "rabbitmq";
        var rabbitMqUsername = configuration["RabbitMQ:Username"] ?? "admin";
        var rabbitMqPassword = configuration["RabbitMQ:Password"] ?? "admin123";

        services.AddMassTransit(x =>
        {
            // 注册消费者
            x.AddConsumer<TodoCreatedConsumer>();

            // 配置RabbitMQ
            x.UsingRabbitMq((context, cfg) =>
            {
                cfg.Host(rabbitMqHost, "/", h =>
                {
                    h.Username(rabbitMqUsername);
                    h.Password(rabbitMqPassword);
                });

                // 配置消费者端点
                cfg.ConfigureEndpoints(context);
            });
        });

        return services;
    }
}
