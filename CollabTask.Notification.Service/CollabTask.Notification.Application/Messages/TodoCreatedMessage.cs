namespace CollabTask.Notification.Application.Messages;

/// <summary>
/// Todo创建完成的消息（从Todo Service接收）
/// </summary>
public class TodoCreatedMessage
{
    public Guid TodoId { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid? UserId { get; set; }
    public Guid? TeamId { get; set; }
    public DateTime CreatedAt { get; set; }
}
