using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Consul;
using CollabTask.Shared.ServiceDiscovery;
using CollabTask.Shared.Tracing;
using CollabTask.API.Gateway.Middleware;
using CollabTask.API.Gateway;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Docker 环境配置（如果存在）
if (File.Exists("appsettings.Docker.json"))
{
    builder.Configuration.AddJsonFile("appsettings.Docker.json", optional: true, reloadOnChange: true);
}

// 配置 Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// 添加 Ocelot 配置
builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// 添加 Ocelot 和 Consul 服务发现（必须在配置加载后）
// 使用自定义的 ConsulServiceBuilder，确保优先使用 ServiceAddress 而不是 Node.Name
builder.Services.AddOcelot(builder.Configuration).AddConsul<CustomConsulServiceBuilder>();

// 添加服务发现客户端（用于其他用途）
builder.Services.AddConsul(builder.Configuration);
builder.Services.AddScoped<ServiceDiscoveryClient>();
builder.Services.AddHttpClient();

// 添加 OpenTelemetry 追踪
builder.Services.AddOpenTelemetryTracing(builder.Configuration, "CollabTask.API.Gateway");

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddControllersWithViews(); // 支持视图
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "CollabTask API Gateway",
        Version = "v1",
        Description = "API 网关 - 统一入口"
    });
});

// CORS 配置
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors();

// 使用白名单中间件，在 Ocelot 之前处理健康检查等路径
// 重要：必须在 UseRouting 和 MapControllers 之前，确保在 Ocelot 之前执行
app.UseGatewayWhitelist();

app.MapControllers();

// 注册健康检查路由（作为备用，但主要在白名单中间件中处理）
app.MapGet("/gateway-health", () => Results.Ok(new { status = "healthy", service = "API Gateway", timestamp = DateTime.UtcNow })).WithTags("Health");
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "API Gateway", timestamp = DateTime.UtcNow })).WithTags("Health");

// 注册 API Gateway 到 Consul（必须在 Ocelot 之前）
app.UseConsul(builder.Configuration);

// 配置 Ocelot 管道，在 Ocelot 处理之前拦截白名单路径
var ocelotPipelineConfig = new OcelotPipelineConfiguration
{
    PreErrorResponderMiddleware = async (context, next) =>
    {
        var path = context.Request.Path.Value ?? string.Empty;
        
        // 白名单路径列表
        var whitelistPaths = new[] { "/gateway-health", "/health", "/status", "/api/status" };
        
        // 检查是否是白名单路径
        if (whitelistPaths.Any(p => path.Equals(p, StringComparison.OrdinalIgnoreCase) || 
                                     path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
        {
            // 健康检查路径，直接返回响应
            if (path.Equals("/gateway-health", StringComparison.OrdinalIgnoreCase) || 
                path.Equals("/health", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json; charset=utf-8";
                var response = new { status = "healthy", service = "API Gateway", timestamp = DateTime.UtcNow };
                await context.Response.WriteAsJsonAsync(response);
                return; // 不继续传递给 Ocelot
            }
            
            // 其他白名单路径，继续传递给下一个中间件（路由处理）
            await next.Invoke();
            return;
        }
        
        // 非白名单路径，继续传递给 Ocelot
        await next.Invoke();
    }
};

// Ocelot 必须在 MapControllers 之后
// 使用配置的管道，白名单路径会在 PreErrorResponderMiddleware 中被拦截
try
{
    await app.UseOcelot(ocelotPipelineConfig);
}
catch (Exception ex)
{
    Log.Fatal(ex, "Failed to start Ocelot");
    throw;
}

// 服务状态监控页面（内嵌 HTML）
app.MapGet("/status", () =>
{
    var html = @"
<!DOCTYPE html>
<html>
<head>
    <title>服务状态监控</title>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <style>
        * { margin: 0; padding: 0; box-sizing: border-box; }
        body {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            padding: 20px;
            min-height: 100vh;
        }
        .container { max-width: 1200px; margin: 0 auto; }
        .header {
            background: white;
            padding: 20px;
            border-radius: 10px;
            margin-bottom: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .header h1 { color: #333; margin-bottom: 10px; }
        .status-badge {
            display: inline-block;
            padding: 5px 15px;
            border-radius: 20px;
            font-size: 14px;
            font-weight: bold;
            margin-left: 10px;
        }
        .status-healthy { background: #10b981; color: white; }
        .status-degraded { background: #f59e0b; color: white; }
        .status-unhealthy { background: #ef4444; color: white; }
        .services-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
            gap: 20px;
        }
        .service-card {
            background: white;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .service-header {
            display: flex;
            justify-content: space-between;
            align-items: center;
            margin-bottom: 15px;
            padding-bottom: 15px;
            border-bottom: 1px solid #e5e7eb;
        }
        .service-name { font-size: 18px; font-weight: bold; color: #333; }
        .instance-list { margin-top: 15px; }
        .instance-item {
            padding: 10px;
            background: #f9fafb;
            border-radius: 5px;
            margin-bottom: 10px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        .instance-address { font-family: monospace; color: #6b7280; font-size: 14px; }
        .refresh-btn {
            background: #667eea;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 5px;
            cursor: pointer;
            font-size: 14px;
            margin-top: 20px;
        }
        .refresh-btn:hover { background: #5568d3; }
        .timestamp { color: #6b7280; font-size: 12px; margin-top: 10px; }
        .loading { text-align: center; padding: 40px; color: white; }
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""header"">
            <h1>CollabTask 服务状态监控</h1>
            <div>
                <span>总体状态:</span>
                <span id=""overall-status"" class=""status-badge"">检查中...</span>
            </div>
            <button class=""refresh-btn"" onclick=""refreshStatus()"">刷新状态</button>
            <div class=""timestamp"" id=""last-update"">最后更新: --</div>
        </div>
        <div id=""loading"" class=""loading"">正在加载服务状态...</div>
        <div id=""services-container"" class=""services-grid"" style=""display: none;""></div>
    </div>
    <script>
        async function loadStatus() {
            try {
                const response = await fetch('/api/status/services');
                const data = await response.json();
                document.getElementById('loading').style.display = 'none';
                document.getElementById('services-container').style.display = 'grid';
                updateOverallStatus(data.services);
                renderServices(data.services);
                document.getElementById('last-update').textContent = 
                    '最后更新: ' + new Date(data.timestamp).toLocaleString('zh-CN');
            } catch (error) {
                console.error('Error loading status:', error);
                document.getElementById('loading').innerHTML = 
                    '<div style=""color: #ef4444;"">加载失败，请检查服务是否运行</div>';
            }
        }
        function updateOverallStatus(services) {
            const allHealthy = services.every(s => s.isHealthy);
            const someHealthy = services.some(s => s.isHealthy);
            const statusBadge = document.getElementById('overall-status');
            if (allHealthy) {
                statusBadge.textContent = '全部健康';
                statusBadge.className = 'status-badge status-healthy';
            } else if (someHealthy) {
                statusBadge.textContent = '部分异常';
                statusBadge.className = 'status-badge status-degraded';
            } else {
                statusBadge.textContent = '服务异常';
                statusBadge.className = 'status-badge status-unhealthy';
            }
        }
        function renderServices(services) {
            const container = document.getElementById('services-container');
            container.innerHTML = services.map(service => `
                <div class=""service-card"">
                    <div class=""service-header"">
                        <div class=""service-name"">${service.serviceName}</div>
                        <span class=""status-badge ${getStatusClass(service.status)}"">
                            ${service.status}
                        </span>
                    </div>
                    <div>
                        <div>实例数: ${service.instanceCount}</div>
                        <div>健康实例: ${service.healthyInstanceCount}</div>
                        ${service.instances && service.instances.length > 0 ? `
                            <div class=""instance-list"">
                                ${service.instances.map(instance => `
                                    <div class=""instance-item"">
                                        <div>
                                            <div class=""instance-address"">${instance.address}</div>
                                            <div style=""font-size: 12px; color: #6b7280;"">${instance.instanceId}</div>
                                        </div>
                                        <span class=""status-badge ${instance.isHealthy ? 'status-healthy' : 'status-unhealthy'}"">
                                            ${instance.isHealthy ? '健康' : '异常'}
                                        </span>
                                    </div>
                                `).join('')}
                            </div>
                        ` : '<div style=""color: #6b7280; margin-top: 10px;"">无运行实例</div>'}
                    </div>
                </div>
            `).join('');
        }
        function getStatusClass(status) {
            switch(status.toLowerCase()) {
                case 'healthy': return 'status-healthy';
                case 'degraded': return 'status-degraded';
                case 'unhealthy':
                case 'notregistered':
                case 'error': return 'status-unhealthy';
                default: return 'status-degraded';
            }
        }
        function refreshStatus() {
            document.getElementById('loading').style.display = 'block';
            document.getElementById('services-container').style.display = 'none';
            loadStatus();
        }
        loadStatus();
        setInterval(loadStatus, 30000);
    </script>
</body>
</html>";
    return Results.Content(html, "text/html");
});

try
{
    Log.Information("Starting API Gateway");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "API Gateway terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
