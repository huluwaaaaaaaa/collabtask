using Microsoft.AspNetCore.Http;
using Ocelot.Logging;
using Ocelot.Provider.Consul;
using Ocelot.Provider.Consul.Interfaces;
using Ocelot.ServiceDiscovery.Providers;
using Ocelot.Values;
using Consul;

namespace CollabTask.API.Gateway;

/// <summary>
/// 自定义 Consul 服务构建器
/// 优先使用 ServiceAddress 而不是 Node.Name
/// </summary>
public class CustomConsulServiceBuilder : DefaultConsulServiceBuilder
{
    public CustomConsulServiceBuilder(
        IHttpContextAccessor contextAccessor,
        IConsulClientFactory clientFactory,
        IOcelotLoggerFactory loggerFactory)
        : base(contextAccessor, clientFactory, loggerFactory)
    {
    }

    protected override string GetDownstreamHost(ServiceEntry entry, Node node)
    {
        // 优先使用 ServiceAddress（服务注册时指定的地址，如 "identity-service"）
        // 这样可以确保在 Docker 网络中使用容器名称进行解析
        if (!string.IsNullOrEmpty(entry.Service.Address))
        {
            return entry.Service.Address;
        }
        
        // 如果 ServiceAddress 为空，使用 Node.Address（IP 地址）
        if (node != null && !string.IsNullOrEmpty(node.Address))
        {
            return node.Address;
        }
        
        // 最后才使用 Node.Name（通常是容器 ID，不可解析）
        return node?.Name ?? "localhost";
    }
}

