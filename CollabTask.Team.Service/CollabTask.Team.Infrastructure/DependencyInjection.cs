using CollabTask.Team.Domain.Interfaces;
using CollabTask.Team.Infrastructure.Data;
using CollabTask.Team.Infrastructure.Repositories;
using CollabTask.Shared.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CollabTask.Team.Infrastructure;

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
        services.AddDbContext<TeamDbContext>(options =>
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
        services.AddScoped<ITeamRepository, TeamRepository>();
        services.AddScoped<ITeamMemberRepository, TeamMemberRepository>();

        return services;
    }
}
