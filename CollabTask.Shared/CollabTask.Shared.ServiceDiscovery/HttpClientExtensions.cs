using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.Logging;

namespace CollabTask.Shared.ServiceDiscovery;

/// <summary>
/// HTTP 客户端扩展（支持服务发现）
/// </summary>
public static class HttpClientExtensions
{
    /// <summary>
    /// 添加支持服务发现的 HTTP 客户端
    /// </summary>
    public static IServiceCollection AddServiceDiscoveryHttpClient(
        this IServiceCollection services,
        string clientName,
        string serviceName)
    {
        services.AddHttpClient(clientName)
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler())
            .AddHttpMessageHandler(provider =>
            {
                var serviceDiscovery = provider.GetRequiredService<ServiceDiscoveryClient>();
                var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger<ServiceDiscoveryHandler>();
                return new ServiceDiscoveryHandler(serviceDiscovery, serviceName, logger);
            });

        return services;
    }
}

/// <summary>
/// 服务发现 HTTP 消息处理器
/// </summary>
public class ServiceDiscoveryHandler : DelegatingHandler
{
    private readonly ServiceDiscoveryClient _serviceDiscovery;
    private readonly string _serviceName;
    private readonly ILogger<ServiceDiscoveryHandler> _logger;

    public ServiceDiscoveryHandler(
        ServiceDiscoveryClient serviceDiscovery,
        string serviceName,
        ILogger<ServiceDiscoveryHandler> logger)
    {
        _serviceDiscovery = serviceDiscovery;
        _serviceName = serviceName;
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        try
        {
            // 通过服务发现获取服务地址（带重试机制）
            var serviceAddress = await _serviceDiscovery.GetServiceAddressAsync(_serviceName);
            
            if (string.IsNullOrEmpty(serviceAddress))
            {
                _logger.LogError("Service {ServiceName} not found during HTTP request routing", _serviceName);
                throw new InvalidOperationException(
                    $"Service {_serviceName} not found. Please ensure the service is registered with Consul and is healthy.");
            }

            // 替换请求 URI 中的主机部分
            var originalUri = request.RequestUri;
            if (originalUri != null)
            {
                var serviceUri = new Uri(serviceAddress);
                var newUri = new UriBuilder(originalUri)
                {
                    Scheme = serviceUri.Scheme,
                    Host = serviceUri.Host,
                    Port = serviceUri.Port
                };
                request.RequestUri = newUri.Uri;
                
                _logger.LogDebug(
                    "Routed request to service {ServiceName} at {ServiceAddress} (Original: {OriginalUri})",
                    _serviceName, serviceAddress, originalUri);
            }

            return await base.SendAsync(request, cancellationToken);
        }
        catch (InvalidOperationException)
        {
            // 重新抛出服务未找到异常
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error during service discovery for {ServiceName} while processing HTTP request: {ErrorMessage}",
                _serviceName, ex.Message);
            throw;
        }
    }
}
