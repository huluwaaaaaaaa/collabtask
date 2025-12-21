using CollabTask.Identity.Application;
using CollabTask.Identity.Infrastructure;
using CollabTask.Shared.ServiceDiscovery;
using CollabTask.Shared.Tracing;
using CollabTask.Shared.Configuration;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Docker 环境配置（如果存在）
if (File.Exists("appsettings.Docker.json"))
{
    builder.Configuration.AddJsonFile("appsettings.Docker.json", optional: true, reloadOnChange: true);
}

// 添加Consul配置中心支持（可选，如果Consul不可用会降级到本地配置）
var consulAddress = builder.Configuration["Consul:Address"] ?? "http://localhost:8500";
var useConsulConfig = builder.Configuration.GetValue<bool>("Consul:UseConfigCenter", false);
if (useConsulConfig)
{
    // 使用服务特定的配置前缀：identity-service
    var serviceId = builder.Configuration["Service:Id"] ?? "identity-service";
    var configPrefix = $"services/{serviceId}";
    builder.Configuration.AddConsulConfiguration(consulAddress, configPrefix, optional: true);
}

// 配置 Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "CollabTask Identity API",
        Version = "v1",
        Description = "身份认证和授权服务 API"
    });
});

// 添加应用层和基础设施层
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// 添加 Consul 服务注册
builder.Services.AddConsul(builder.Configuration);

// 添加 OpenTelemetry 追踪
builder.Services.AddOpenTelemetryTracing(builder.Configuration, "CollabTask.Identity.Service");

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

// 自动迁移数据库
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<CollabTask.Identity.Infrastructure.Data.IdentityDbContext>();
        context.Database.EnsureCreated();
        Log.Information("Database initialized successfully");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while initializing the database");
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseCors();
app.MapControllers();

// 注册服务到 Consul
app.UseConsul(builder.Configuration);

// 健康检查
app.MapGet("/health", () => Results.Ok(new 
{ 
    status = "healthy", 
    service = "Identity Service",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
}));

try
{
    Log.Information("Starting Identity Service");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Identity Service terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
