using Consul;
using Microsoft.Extensions.Configuration;
using System.Text;
using System.Text.Json;

namespace CollabTask.Shared.Configuration;

/// <summary>
/// Consul配置提供程序
/// </summary>
public class ConsulConfigurationProvider : ConfigurationProvider
{
    private readonly string _consulAddress;
    private readonly string _prefix;
    private readonly IConsulClient _consulClient;

    public ConsulConfigurationProvider(string consulAddress, string prefix = "appsettings")
    {
        _consulAddress = consulAddress;
        _prefix = prefix;
        _consulClient = new ConsulClient(config =>
        {
            config.Address = new Uri(consulAddress);
        });
    }

    public override void Load()
    {
        try
        {
            var kvPairs = _consulClient.KV.List(_prefix).Result;
            if (kvPairs?.Response != null)
            {
                foreach (var kvPair in kvPairs.Response)
                {
                    var key = kvPair.Key.Replace(_prefix + "/", "").Replace("/", ":");
                    var value = Encoding.UTF8.GetString(kvPair.Value);
                    
                    // 尝试解析JSON值
                    if (value.TrimStart().StartsWith("{") || value.TrimStart().StartsWith("["))
                    {
                        try
                        {
                            var jsonDoc = JsonDocument.Parse(value);
                            FlattenJson(key, jsonDoc.RootElement, Data);
                        }
                        catch
                        {
                            // 如果不是有效JSON，直接使用原始值
                            Data[key] = value;
                        }
                    }
                    else
                    {
                        Data[key] = value;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // 如果Consul不可用，记录错误但不抛出异常（允许降级到本地配置）
            System.Diagnostics.Debug.WriteLine($"Failed to load configuration from Consul: {ex.Message}");
        }
        
        // 记录加载的配置项数量（用于验证）
        if (Data.Count > 0)
        {
            System.Diagnostics.Debug.WriteLine($"Loaded {Data.Count} configuration items from Consul prefix: {_prefix}");
        }
    }

    private void FlattenJson(string prefix, JsonElement element, IDictionary<string, string?> data)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var property in element.EnumerateObject())
                {
                    FlattenJson($"{prefix}:{property.Name}", property.Value, data);
                }
                break;
            case JsonValueKind.Array:
                var index = 0;
                foreach (var item in element.EnumerateArray())
                {
                    FlattenJson($"{prefix}:{index}", item, data);
                    index++;
                }
                break;
            case JsonValueKind.String:
            case JsonValueKind.Number:
            case JsonValueKind.True:
            case JsonValueKind.False:
            case JsonValueKind.Null:
                data[prefix] = element.ToString();
                break;
        }
    }
}

/// <summary>
/// Consul配置源
/// </summary>
public class ConsulConfigurationSource : IConfigurationSource
{
    private readonly string _consulAddress;
    private readonly string _prefix;

    public ConsulConfigurationSource(string consulAddress, string prefix = "appsettings")
    {
        _consulAddress = consulAddress;
        _prefix = prefix;
    }

    public IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        return new ConsulConfigurationProvider(_consulAddress, _prefix);
    }
}

/// <summary>
/// Consul配置扩展方法
/// </summary>
public static class ConsulConfigurationExtensions
{
    /// <summary>
    /// 添加Consul配置源
    /// </summary>
    public static IConfigurationBuilder AddConsulConfiguration(
        this IConfigurationBuilder builder,
        string consulAddress,
        string prefix = "appsettings",
        bool optional = true)
    {
        return builder.Add(new ConsulConfigurationSource(consulAddress, prefix));
    }
}
