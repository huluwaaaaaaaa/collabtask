using CollabTask.Shared.ServiceDiscovery;
using CollabTask.Shared.Tracing;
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

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "CollabTask Notification API",
        Version = "v1",
        Description = "通知服务 API"
    });
});

// 添加 Consul 服务注册
builder.Services.AddConsul(builder.Configuration);

// 添加 OpenTelemetry 追踪
builder.Services.AddOpenTelemetryTracing(builder.Configuration, "CollabTask.Notification.Service");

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
app.MapControllers();

// 注册服务到 Consul
app.UseConsul(builder.Configuration);

// 健康检查
app.MapGet("/health", () => Results.Ok(new 
{ 
    status = "healthy", 
    service = "Notification Service",
    timestamp = DateTime.UtcNow,
    version = "1.0.0"
}));

try
{
    Log.Information("Starting Notification Service");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Notification Service terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
