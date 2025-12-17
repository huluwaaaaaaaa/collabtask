using CollabTask.Shared.ServiceDiscovery;
using Microsoft.AspNetCore.Mvc;

namespace CollabTask.API.Gateway.Controllers;

/// <summary>
/// 服务状态监控控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class StatusController : ControllerBase
{
    private readonly ServiceDiscoveryClient _serviceDiscovery;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<StatusController> _logger;

    public StatusController(
        ServiceDiscoveryClient serviceDiscovery,
        IHttpClientFactory httpClientFactory,
        ILogger<StatusController> logger)
    {
        _serviceDiscovery = serviceDiscovery;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有服务的状态
    /// </summary>
    [HttpGet("services")]
    public async Task<IActionResult> GetServicesStatus()
    {
        var services = new[] { "APIGateway", "IdentityService", "TodoService", "TeamService", "NotificationService" };
        var statusList = new List<ServiceStatus>();

        foreach (var serviceName in services)
        {
            var status = await GetServiceStatusAsync(serviceName);
            statusList.Add(status);
        }

        return Ok(new
        {
            timestamp = DateTime.UtcNow,
            services = statusList
        });
    }

    /// <summary>
    /// 获取指定服务的状态
    /// </summary>
    [HttpGet("services/{serviceName}")]
    public async Task<IActionResult> GetServiceStatus(string serviceName)
    {
        var status = await GetServiceStatusAsync(serviceName);
        return Ok(status);
    }

    /// <summary>
    /// 获取服务健康检查汇总
    /// </summary>
    [HttpGet("health")]
    public async Task<IActionResult> GetHealthSummary()
    {
        var services = new[] { "APIGateway", "IdentityService", "TodoService", "TeamService", "NotificationService" };
        var healthChecks = new List<ServiceHealthCheck>();

        foreach (var serviceName in services)
        {
            var instances = await _serviceDiscovery.GetServiceInstancesAsync(serviceName);
            var isHealthy = instances.Any();

            healthChecks.Add(new ServiceHealthCheck
            {
                ServiceName = serviceName,
                IsHealthy = isHealthy,
                InstanceCount = instances.Count,
                Instances = instances.Select(i => (object)new
                {
                    i.Id,
                    i.Address,
                    i.Port,
                    Status = "Healthy"
                }).ToList()
            });
        }

        var allHealthy = healthChecks.All(h => h.IsHealthy);

        return Ok(new
        {
            status = allHealthy ? "healthy" : "degraded",
            timestamp = DateTime.UtcNow,
            services = healthChecks
        });
    }

    private async Task<ServiceStatus> GetServiceStatusAsync(string serviceName)
    {
        try
        {
            // 1. 通过服务发现获取服务实例
            var instances = await _serviceDiscovery.GetServiceInstancesAsync(serviceName);
            
            if (!instances.Any())
            {
                return new ServiceStatus
                {
                    ServiceName = serviceName,
                    Status = "NotRegistered",
                    IsHealthy = false,
                    InstanceCount = 0,
                    Message = "Service not found in Consul"
                };
            }

            // 2. 检查每个实例的健康状态
            var healthChecks = new List<InstanceHealthCheck>();
            var httpClient = _httpClientFactory.CreateClient();
            httpClient.Timeout = TimeSpan.FromSeconds(3);

            foreach (var instance in instances)
            {
                try
                {
                    var healthUrl = $"http://{instance.Address}:{instance.Port}/health";
                    var response = await httpClient.GetAsync(healthUrl);
                    var isHealthy = response.IsSuccessStatusCode;
                    var responseBody = await response.Content.ReadAsStringAsync();

                    healthChecks.Add(new InstanceHealthCheck
                    {
                        InstanceId = instance.Id,
                        Address = $"{instance.Address}:{instance.Port}",
                        IsHealthy = isHealthy,
                        ResponseTime = response.Headers.Date?.DateTime ?? DateTime.UtcNow,
                        Details = responseBody
                    });
                }
                catch (Exception ex)
                {
                    healthChecks.Add(new InstanceHealthCheck
                    {
                        InstanceId = instance.Id,
                        Address = $"{instance.Address}:{instance.Port}",
                        IsHealthy = false,
                        Error = ex.Message
                    });
                }
            }

            var allHealthy = healthChecks.All(h => h.IsHealthy);
            var healthyCount = healthChecks.Count(h => h.IsHealthy);

            return new ServiceStatus
            {
                ServiceName = serviceName,
                Status = allHealthy ? "Healthy" : (healthyCount > 0 ? "Degraded" : "Unhealthy"),
                IsHealthy = allHealthy,
                InstanceCount = instances.Count,
                HealthyInstanceCount = healthyCount,
                Instances = healthChecks,
                LastChecked = DateTime.UtcNow
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking status for service {ServiceName}", serviceName);
            return new ServiceStatus
            {
                ServiceName = serviceName,
                Status = "Error",
                IsHealthy = false,
                Message = ex.Message
            };
        }
    }
}

/// <summary>
/// 服务状态
/// </summary>
public class ServiceStatus
{
    public string ServiceName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // Healthy, Degraded, Unhealthy, NotRegistered, Error
    public bool IsHealthy { get; set; }
    public int InstanceCount { get; set; }
    public int HealthyInstanceCount { get; set; }
    public string? Message { get; set; }
    public DateTime LastChecked { get; set; }
    public List<InstanceHealthCheck> Instances { get; set; } = new();
}

/// <summary>
/// 实例健康检查
/// </summary>
public class InstanceHealthCheck
{
    public string InstanceId { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public bool IsHealthy { get; set; }
    public DateTime? ResponseTime { get; set; }
    public string? Details { get; set; }
    public string? Error { get; set; }
}

/// <summary>
/// 服务健康检查汇总
/// </summary>
public class ServiceHealthCheck
{
    public string ServiceName { get; set; } = string.Empty;
    public bool IsHealthy { get; set; }
    public int InstanceCount { get; set; }
    public List<object> Instances { get; set; } = new();
}
