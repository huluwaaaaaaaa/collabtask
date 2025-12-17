using Microsoft.AspNetCore.Mvc;
using CollabTask.Shared.ServiceDiscovery;

namespace CollabTask.API.Gateway.Controllers;

/// <summary>
/// 健康检查控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ServiceDiscoveryClient _serviceDiscovery;
    private readonly ILogger<HealthController> _logger;

    public HealthController(
        ServiceDiscoveryClient serviceDiscovery,
        ILogger<HealthController> logger)
    {
        _serviceDiscovery = serviceDiscovery;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有服务的健康状态
    /// </summary>
    [HttpGet("all")]
    public async Task<IActionResult> GetAllServicesHealth()
    {
        var services = new[] { "IdentityService", "TodoService", "TeamService", "NotificationService" };
        var healthStatus = new Dictionary<string, object>();

        foreach (var serviceName in services)
        {
            try
            {
                var instances = await _serviceDiscovery.GetServiceInstancesAsync(serviceName);
                healthStatus[serviceName] = new
                {
                    registered = instances.Any(),
                    instanceCount = instances.Count,
                    instances = instances.Select(i => new
                    {
                        i.Id,
                        i.Address,
                        i.Port,
                        status = "registered"
                    })
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking health for {ServiceName}", serviceName);
                healthStatus[serviceName] = new
                {
                    registered = false,
                    error = ex.Message
                };
            }
        }

        return Ok(new
        {
            timestamp = DateTime.UtcNow,
            services = healthStatus
        });
    }
}
