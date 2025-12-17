using System.Net.Http.Json;
using CollabTask.Shared.ServiceDiscovery;
using Microsoft.Extensions.Logging;

namespace CollabTask.Todo.Infrastructure.Services;

/// <summary>
/// Identity Service 客户端（服务间通信示例）
/// </summary>
public interface IIdentityServiceClient
{
    Task<bool> ValidateUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Dictionary<string, object>?> GetUserInfoAsync(Guid userId, CancellationToken cancellationToken = default);
}

public class IdentityServiceClient : IIdentityServiceClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ServiceDiscoveryClient _serviceDiscovery;
    private readonly ILogger<IdentityServiceClient> _logger;

    public IdentityServiceClient(
        IHttpClientFactory httpClientFactory,
        ServiceDiscoveryClient serviceDiscovery,
        ILogger<IdentityServiceClient> logger)
    {
        _httpClientFactory = httpClientFactory;
        _serviceDiscovery = serviceDiscovery;
        _logger = logger;
    }

    public async Task<bool> ValidateUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            // 通过服务发现获取 Identity Service 地址
            var serviceAddress = await _serviceDiscovery.GetServiceAddressAsync("IdentityService");
            if (string.IsNullOrEmpty(serviceAddress))
            {
                _logger.LogWarning("IdentityService not found via service discovery");
                return false;
            }

            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync(
                $"{serviceAddress}/api/auth/users/{userId}/validate",
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating user {UserId}", userId);
            return false;
        }
    }

    public async Task<Dictionary<string, object>?> GetUserInfoAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        try
        {
            var serviceAddress = await _serviceDiscovery.GetServiceAddressAsync("IdentityService");
            if (string.IsNullOrEmpty(serviceAddress))
            {
                _logger.LogWarning("IdentityService not found via service discovery");
                return null;
            }

            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.GetAsync(
                $"{serviceAddress}/api/auth/users/{userId}",
                cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Dictionary<string, object>>(cancellationToken: cancellationToken);
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user info for {UserId}", userId);
            return null;
        }
    }
}
