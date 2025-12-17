namespace CollabTask.API.Gateway.Middleware;

/// <summary>
/// API Gateway 白名单中间件
/// 用于在 Ocelot 之前处理某些路径（如健康检查、状态监控等）
/// </summary>
public class GatewayWhitelistMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GatewayWhitelistMiddleware> _logger;
    private static readonly HashSet<string> WhitelistPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/gateway-health",
        "/health",
        "/status",
        "/api/status",
        "/swagger",
        "/swagger/index.html",
        "/swagger/v1/swagger.json"
    };

    public GatewayWhitelistMiddleware(RequestDelegate next, ILogger<GatewayWhitelistMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        // 检查是否是白名单路径（健康检查等）
        if (IsWhitelisted(path))
        {
            // 白名单路径，直接处理，不传递给 Ocelot
            if (path.Equals("/gateway-health", StringComparison.OrdinalIgnoreCase) || 
                path.Equals("/health", StringComparison.OrdinalIgnoreCase))
            {
                // 直接返回健康检查响应，不继续传递
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json; charset=utf-8";
                var response = new { status = "healthy", service = "API Gateway", timestamp = DateTime.UtcNow };
                await context.Response.WriteAsJsonAsync(response);
                return; // 重要：直接返回，不调用 _next
            }
            
            // 其他白名单路径（如 /status），传递给下一个中间件（路由处理）
            await _next(context);
            return;
        }

        // 非白名单路径，传递给 Ocelot
        await _next(context);
    }

    private static bool IsWhitelisted(string path)
    {
        if (string.IsNullOrEmpty(path))
            return false;

        // 精确匹配
        if (WhitelistPaths.Contains(path))
            return true;

        // 前缀匹配（用于 Swagger 等）
        foreach (var whitelistPath in WhitelistPaths)
        {
            if (path.StartsWith(whitelistPath, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }
}

/// <summary>
/// 白名单中间件扩展方法
/// </summary>
public static class GatewayWhitelistMiddlewareExtensions
{
    public static IApplicationBuilder UseGatewayWhitelist(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<GatewayWhitelistMiddleware>();
    }
}
