using System.Reflection;
using CollabTask.Todo.Application.Mappings;
using CollabTask.Todo.Application.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace CollabTask.Todo.Application;

/// <summary>
/// 依赖注入配置
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

        // AutoMapper
        services.AddAutoMapper(typeof(MappingProfile));

        // FluentValidation
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // 异步任务服务（类似Java的CompletableFuture）
        services.AddSingleton<IAsyncTaskService, AsyncTaskService>();

        return services;
    }
}
