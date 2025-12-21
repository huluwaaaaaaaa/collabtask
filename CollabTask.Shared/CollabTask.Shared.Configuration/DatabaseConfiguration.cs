using Microsoft.Extensions.Configuration;

namespace CollabTask.Shared.Configuration;

/// <summary>
/// 数据库配置辅助类
/// </summary>
public static class DatabaseConfiguration
{
    /// <summary>
    /// 优化连接字符串，添加连接池配置
    /// </summary>
    /// <param name="baseConnectionString">基础连接字符串</param>
    /// <param name="minPoolSize">最小连接池大小（默认5）</param>
    /// <param name="maxPoolSize">最大连接池大小（默认50）</param>
    /// <param name="connectionTimeout">连接超时时间（秒，默认30）</param>
    /// <returns>优化后的连接字符串</returns>
    public static string OptimizeConnectionString(
        string baseConnectionString,
        int minPoolSize = 5,
        int maxPoolSize = 50,
        int connectionTimeout = 30)
    {
        if (string.IsNullOrWhiteSpace(baseConnectionString))
        {
            throw new ArgumentException("Connection string cannot be null or empty", nameof(baseConnectionString));
        }

        // 移除末尾的分号（如果有）
        var connectionString = baseConnectionString.TrimEnd(';');

        // 检查是否已包含这些参数
        var parameters = new List<string>();

        if (!connectionString.Contains("Min Pool Size", StringComparison.OrdinalIgnoreCase))
        {
            parameters.Add($"Min Pool Size={minPoolSize}");
        }

        if (!connectionString.Contains("Max Pool Size", StringComparison.OrdinalIgnoreCase))
        {
            parameters.Add($"Max Pool Size={maxPoolSize}");
        }

        if (!connectionString.Contains("Pooling", StringComparison.OrdinalIgnoreCase))
        {
            parameters.Add("Pooling=true");
        }

        if (!connectionString.Contains("Connection Timeout", StringComparison.OrdinalIgnoreCase))
        {
            parameters.Add($"Connection Timeout={connectionTimeout}");
        }

        if (!connectionString.Contains("Connection Lifetime", StringComparison.OrdinalIgnoreCase))
        {
            // 0表示不限制连接生命周期
            parameters.Add("Connection Lifetime=0");
        }

        // 添加参数到连接字符串
        if (parameters.Any())
        {
            connectionString += ";" + string.Join(";", parameters);
        }

        return connectionString;
    }

    /// <summary>
    /// 从配置中构建连接字符串
    /// 优先从配置中心读取数据库连接信息，如果没有则使用连接字符串
    /// </summary>
    public static string BuildConnectionString(
        IConfiguration configuration,
        string connectionStringKey = "DefaultConnection")
    {
        // 优先从配置中心读取数据库连接信息
        var server = configuration["Database:Server"];
        var database = configuration["Database:Database"];
        var userId = configuration["Database:UserId"];
        var password = configuration["Database:Password"];
        var port = configuration["Database:Port"] ?? "1433";
        var trustServerCertificate = configuration["Database:TrustServerCertificate"] ?? "True";
        var multipleActiveResultSets = configuration["Database:MultipleActiveResultSets"] ?? "true";

        // 如果配置中心有数据库连接信息，则构建连接字符串
        if (!string.IsNullOrWhiteSpace(server) && 
            !string.IsNullOrWhiteSpace(database) && 
            !string.IsNullOrWhiteSpace(userId) && 
            !string.IsNullOrWhiteSpace(password))
        {
            var connectionString = $"Server={server},{port};Database={database};User Id={userId};Password={password};TrustServerCertificate={trustServerCertificate};MultipleActiveResultSets={multipleActiveResultSets}";
            return connectionString;
        }

        // 如果没有配置中心信息，则使用传统的连接字符串
        var baseConnectionString = configuration.GetConnectionString(connectionStringKey);
        if (string.IsNullOrWhiteSpace(baseConnectionString))
        {
            throw new InvalidOperationException(
                $"Database connection information not found. " +
                $"Either provide Database:Server, Database:Database, Database:UserId, Database:Password in configuration center, " +
                $"or provide ConnectionStrings:{connectionStringKey} in configuration.");
        }

        return baseConnectionString;
    }

    /// <summary>
    /// 从配置中获取优化后的连接字符串
    /// </summary>
    public static string GetOptimizedConnectionString(
        IConfiguration configuration,
        string connectionStringKey = "DefaultConnection",
        int? minPoolSize = null,
        int? maxPoolSize = null,
        int? connectionTimeout = null)
    {
        // 先构建基础连接字符串（从配置中心或传统连接字符串）
        var baseConnectionString = BuildConnectionString(configuration, connectionStringKey);

        // 从配置中读取连接池参数，如果没有则使用默认值
        var configMinPoolSize = minPoolSize ?? 
            (int.TryParse(configuration["Database:MinPoolSize"], out var min) ? min : 5);
        var configMaxPoolSize = maxPoolSize ?? 
            (int.TryParse(configuration["Database:MaxPoolSize"], out var max) ? max : 50);
        var configConnectionTimeout = connectionTimeout ?? 
            (int.TryParse(configuration["Database:ConnectionTimeout"], out var timeout) ? timeout : 30);

        return OptimizeConnectionString(baseConnectionString, configMinPoolSize, configMaxPoolSize, configConnectionTimeout);
    }
}
