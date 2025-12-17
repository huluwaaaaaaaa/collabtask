using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using System.Diagnostics;

namespace CollabTask.Shared.Tracing;

/// <summary>
/// OpenTelemetry 追踪扩展方法
/// </summary>
public static class TracingExtensions
{
    /// <summary>
    /// 添加 OpenTelemetry 追踪
    /// </summary>
    public static IServiceCollection AddOpenTelemetryTracing(
        this IServiceCollection services,
        IConfiguration configuration,
        string serviceName)
    {
        var jaegerHost = configuration["Jaeger:Host"] ?? "localhost";
        var jaegerOtlpPort = configuration.GetValue<int>("Jaeger:OtlpPort", 4317); // OTLP gRPC 默认端口
        var enableConsoleExporter = configuration.GetValue<bool>("Jaeger:EnableConsoleExporter", true);

        services.AddOpenTelemetry()
            .WithTracing(builder =>
            {
                builder
                    // 设置服务资源信息
                    .SetResourceBuilder(ResourceBuilder.CreateDefault()
                        .AddService(
                            serviceName: serviceName,
                            serviceVersion: "1.0.0",
                            serviceInstanceId: Environment.MachineName))
                    // ASP.NET Core 自动追踪
                    .AddAspNetCoreInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.EnrichWithHttpRequest = (activity, request) =>
                        {
                            // 添加自定义标签
                            activity.SetTag("http.request.method", request.Method);
                            activity.SetTag("http.request.path", request.Path);
                            activity.SetTag("http.request.query_string", request.QueryString.ToString());
                            
                            // 从请求头中提取追踪信息
                            if (request.Headers.ContainsKey("X-User-Id"))
                            {
                                activity.SetTag("user.id", request.Headers["X-User-Id"].ToString());
                            }
                            
                            if (request.Headers.ContainsKey("X-Request-Id"))
                            {
                                activity.SetTag("request.id", request.Headers["X-Request-Id"].ToString());
                            }
                        };
                        options.EnrichWithHttpResponse = (activity, response) =>
                        {
                            activity.SetTag("http.response.status_code", response.StatusCode);
                        };
                        options.EnrichWithException = (activity, exception) =>
                        {
                            activity.SetTag("error", true);
                            activity.SetTag("error.message", exception.Message);
                            activity.SetTag("error.type", exception.GetType().Name);
                        };
                    })
                    // HTTP 客户端自动追踪
                    .AddHttpClientInstrumentation(options =>
                    {
                        options.RecordException = true;
                        options.EnrichWithHttpRequestMessage = (activity, request) =>
                        {
                            activity.SetTag("http.client.url", request.RequestUri?.ToString());
                            activity.SetTag("http.client.method", request.Method?.Method);
                        };
                        options.EnrichWithHttpResponseMessage = (activity, response) =>
                        {
                            activity.SetTag("http.client.status_code", (int)response.StatusCode);
                        };
                    })
                    // Entity Framework Core 追踪（如果使用）
                    // 注意：EF Core instrumentation 需要单独配置，这里先注释掉
                    // .AddEntityFrameworkCoreInstrumentation(options =>
                    // {
                    //     options.SetDbStatementForText = true;
                    //     options.EnrichWithIDbCommand = (activity, command) =>
                    //     {
                    //         activity.SetTag("db.statement", command.CommandText);
                    //     };
                    // })
                    // 添加自定义 ActivitySource
                    .AddSource(serviceName)
                    // OTLP 导出器（推荐方式，Jaeger 1.35+ 支持）
                    .AddOtlpExporter(options =>
                    {
                        options.Endpoint = new Uri($"http://{jaegerHost}:{jaegerOtlpPort}");
                        options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                    });

                // 开发环境添加控制台导出器
                if (enableConsoleExporter)
                {
                    builder.AddConsoleExporter();
                }
            });

        return services;
    }

    /// <summary>
    /// 创建自定义 ActivitySource
    /// </summary>
    public static ActivitySource CreateActivitySource(string serviceName)
    {
        return new ActivitySource(serviceName);
    }
}
