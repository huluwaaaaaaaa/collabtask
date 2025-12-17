using Consul;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace CollabTask.Shared.ServiceDiscovery;

/// <summary>
/// 服务注册扩展
/// </summary>
public static class ServiceRegistrationExtensions
{
    /// <summary>
    /// 注册 Consul 客户端
    /// </summary>
    public static IServiceCollection AddConsul(this IServiceCollection services, IConfiguration configuration)
    {
        var consulConfig = configuration.GetSection("Consul");
        services.AddSingleton<IConsulClient>(provider =>
        {
            var consulAddress = consulConfig["Address"] ?? "http://localhost:8500";
            return new ConsulClient(config =>
            {
                config.Address = new Uri(consulAddress);
            });
        });

        return services;
    }

    /// <summary>
    /// 注册服务到 Consul（使用 IApplicationBuilder）
    /// </summary>
    public static Microsoft.AspNetCore.Builder.IApplicationBuilder UseConsul(
        this Microsoft.AspNetCore.Builder.IApplicationBuilder app,
        IConfiguration configuration)
    {
        var consulClient = app.ApplicationServices.GetRequiredService<IConsulClient>();
        var lifetime = app.ApplicationServices.GetRequiredService<IHostApplicationLifetime>();
        var loggerFactory = app.ApplicationServices.GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("CollabTask.Shared.ServiceDiscovery.ServiceRegistration");
        var serviceConfig = configuration.GetSection("Service");

        var serviceId = serviceConfig["Id"] ?? Guid.NewGuid().ToString();
        var serviceName = serviceConfig["Name"] ?? "Unknown";
        var serviceAddress = serviceConfig["Address"] ?? "localhost";
        var servicePort = int.Parse(serviceConfig["Port"] ?? "5000");
        var healthCheckPath = serviceConfig["HealthCheck"] ?? "/health";

        // 使用 ServiceAddress 属性（在 Consul.NET 中，Address 属性对应 Consul 的 ServiceAddress 字段）
        var registration = new AgentServiceRegistration
        {
            ID = serviceId,
            Name = serviceName,
            Address = serviceAddress, // 在 Consul.NET 中，Address 属性对应 Consul 的 ServiceAddress
            Port = servicePort,
            Tags = new[] { serviceName, "api" },
            Check = new AgentServiceCheck
            {
                HTTP = $"http://{serviceAddress}:{servicePort}{healthCheckPath}",
                Interval = TimeSpan.FromSeconds(10),
                Timeout = TimeSpan.FromSeconds(5),
                DeregisterCriticalServiceAfter = TimeSpan.FromSeconds(30)
            }
        };

        // 异步注册服务，带重试机制
        _ = Task.Run(async () =>
        {
            const int maxRetries = 5;
            const int retryDelaySeconds = 2;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    logger.LogInformation(
                        "Attempting to register service {ServiceName} (ID: {ServiceId}) with Consul at {ServiceAddress}:{ServicePort} (Attempt {Attempt}/{MaxRetries})",
                        serviceName, serviceId, serviceAddress, servicePort, attempt, maxRetries);

                    var result = await consulClient.Agent.ServiceRegister(registration);
                    
                    if (result.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        logger.LogInformation(
                            "Successfully registered service {ServiceName} (ID: {ServiceId}) with Consul at {ServiceAddress}:{ServicePort}",
                            serviceName, serviceId, serviceAddress, servicePort);
                        return;
                    }
                    else
                    {
                        logger.LogWarning(
                            "Failed to register service {ServiceName} with Consul. Status: {StatusCode} (Attempt {Attempt}/{MaxRetries})",
                            serviceName, result.StatusCode, attempt, maxRetries);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex,
                        "Error registering service {ServiceName} with Consul (Attempt {Attempt}/{MaxRetries}): {ErrorMessage}",
                        serviceName, attempt, maxRetries, ex.Message);

                    if (attempt < maxRetries)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(retryDelaySeconds * attempt));
                    }
                    else
                    {
                        logger.LogCritical(
                            "Failed to register service {ServiceName} with Consul after {MaxRetries} attempts. Service may not be discoverable.",
                            serviceName, maxRetries);
                    }
                }
            }
        });

        // 应用关闭时注销服务（异步处理，避免阻塞）
        lifetime.ApplicationStopping.Register(() =>
        {
            _ = Task.Run(async () =>
            {
                try
                {
                    logger.LogInformation("Deregistering service {ServiceName} (ID: {ServiceId}) from Consul", serviceName, serviceId);
                    var result = await consulClient.Agent.ServiceDeregister(serviceId);
                    
                    if (result.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        logger.LogInformation("Successfully deregistered service {ServiceName} from Consul", serviceName);
                    }
                    else
                    {
                        logger.LogWarning(
                            "Failed to deregister service {ServiceName} from Consul. Status: {StatusCode}",
                            serviceName, result.StatusCode);
                    }
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error deregistering service {ServiceName} from Consul: {ErrorMessage}", serviceName, ex.Message);
                }
            });
        });

        return app;
    }
}
