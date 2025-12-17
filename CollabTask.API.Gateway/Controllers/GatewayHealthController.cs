using Microsoft.AspNetCore.Mvc;

namespace CollabTask.API.Gateway.Controllers;

/// <summary>
/// API Gateway 健康检查控制器
/// </summary>
[ApiController]
[Route("api/gateway")]
public class GatewayHealthController : ControllerBase
{
    /// <summary>
    /// 健康检查
    /// </summary>
    [HttpGet("health")]
    public IActionResult Health()
    {
        return Ok(new { status = "healthy", service = "API Gateway", timestamp = DateTime.UtcNow });
    }
}
