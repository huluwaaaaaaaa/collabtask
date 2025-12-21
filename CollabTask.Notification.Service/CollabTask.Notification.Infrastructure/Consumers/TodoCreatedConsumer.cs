using CollabTask.Notification.Application.Messages;
using CollabTask.Notification.Application.Commands;
using MediatR;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace CollabTask.Notification.Infrastructure.Consumers;

/// <summary>
/// 处理Todo创建事件的消费者
/// </summary>
public class TodoCreatedConsumer : IConsumer<TodoCreatedMessage>
{
    private readonly IMediator _mediator;
    private readonly ILogger<TodoCreatedConsumer> _logger;

    public TodoCreatedConsumer(
        IMediator mediator,
        ILogger<TodoCreatedConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TodoCreatedMessage> context)
    {
        var message = context.Message;
        _logger.LogInformation(
            "Received TodoCreated event. TodoId: {TodoId}, Name: {Name}, UserId: {UserId}, TeamId: {TeamId}",
            message.TodoId, message.Name, message.UserId, message.TeamId);

        try
        {
            // 如果Todo有用户ID，发送通知给该用户
            if (message.UserId.HasValue)
            {
                var command = new CreateNotificationCommand
                {
                    UserId = message.UserId.Value,
                    Title = "新Todo已创建",
                    Message = $"您的Todo \"{message.Name}\" 已成功创建。",
                    Type = "TodoCreated"
                };

                await _mediator.Send(command, context.CancellationToken);
                _logger.LogInformation(
                    "Notification created for user. UserId: {UserId}, TodoId: {TodoId}",
                    message.UserId, message.TodoId);
            }

            // 如果Todo有团队ID，可以发送通知给团队成员
            // 这里简化处理，实际应该查询团队成员列表
            if (message.TeamId.HasValue)
            {
                _logger.LogInformation(
                    "Todo created for team. TeamId: {TeamId}, TodoId: {TodoId}",
                    message.TeamId, message.TodoId);
                // TODO: 实现团队通知逻辑
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error processing TodoCreated event. TodoId: {TodoId}",
                message.TodoId);
            throw;
        }
    }
}
