using Consul;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CollabTask.Shared.ServiceDiscovery;

/// <summary>
/// 服务发现客户端
/// </summary>
public class ServiceDiscoveryClient
{
    private readonly IConsulClient _consulClient;
    private readonly ILogger<ServiceDiscoveryClient> _logger;

    public ServiceDiscoveryClient(IConsulClient consulClient, ILogger<ServiceDiscoveryClient> logger)
    {
        _consulClient = consulClient;
        _logger = logger;
    }

    /// <summary>
    /// 获取服务地址（带重试机制）
    /// </summary>
    public async Task<string?> GetServiceAddressAsync(string serviceName)
    {
        const int maxRetries = 3;
        const int retryDelayMs = 500;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                var queryResult = await _consulClient.Health.Service(serviceName, "", passingOnly: true);
                var service = queryResult.Response?.FirstOrDefault();

                if (service?.Service != null)
                {
                    var address = $"http://{service.Service.Address}:{service.Service.Port}";
                    _logger.LogInformation("Found service {ServiceName} at {Address}", serviceName, address);
                    return address;
                }

                if (attempt < maxRetries)
                {
                    _logger.LogWarning(
                        "Service {ServiceName} not found (Attempt {Attempt}/{MaxRetries}), retrying...",
                        serviceName, attempt, maxRetries);
                    await Task.Delay(retryDelayMs * attempt);
                    continue;
                }

                _logger.LogWarning("Service {ServiceName} not found after {MaxRetries} attempts", serviceName, maxRetries);
                return null;
            }
            catch (Exception ex)
            {
                if (attempt < maxRetries)
                {
                    _logger.LogWarning(ex,
                        "Error discovering service {ServiceName} (Attempt {Attempt}/{MaxRetries}), retrying...",
                        serviceName, attempt, maxRetries);
                    await Task.Delay(retryDelayMs * attempt);
                }
                else
                {
                    _logger.LogError(ex, "Error discovering service {ServiceName} after {MaxRetries} attempts", serviceName, maxRetries);
                    return null;
                }
            }
        }

        return null;
    }

    /// <summary>
    /// 获取所有健康的服务实例（带重试机制）
    /// </summary>
    public async Task<List<ServiceInstance>> GetServiceInstancesAsync(string serviceName)
    {
        const int maxRetries = 3;
        const int retryDelayMs = 500;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                var queryResult = await _consulClient.Health.Service(serviceName, "", passingOnly: true);
                var instances = queryResult.Response?
                    .Select(s => new ServiceInstance
                    {
                        Id = s.Service.ID,
                        Name = s.Service.Service,
                        Address = s.Service.Address,
                        Port = s.Service.Port,
                        Tags = s.Service.Tags?.ToList() ?? new List<string>()
                    })
                    .ToList() ?? new List<ServiceInstance>();

                _logger.LogInformation("Found {Count} instances of service {ServiceName}", instances.Count, serviceName);
                return instances;
            }
            catch (Exception ex)
            {
                if (attempt < maxRetries)
                {
                    _logger.LogWarning(ex,
                        "Error discovering service instances for {ServiceName} (Attempt {Attempt}/{MaxRetries}), retrying...",
                        serviceName, attempt, maxRetries);
                    await Task.Delay(retryDelayMs * attempt);
                }
                else
                {
                    _logger.LogError(ex, "Error discovering service instances for {ServiceName} after {MaxRetries} attempts", serviceName, maxRetries);
                    return new List<ServiceInstance>();
                }
            }
        }

        return new List<ServiceInstance>();
    }
}

/// <summary>
/// 服务实例信息
/// </summary>
public class ServiceInstance
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Port { get; set; }
    public List<string> Tags { get; set; } = new();
}
