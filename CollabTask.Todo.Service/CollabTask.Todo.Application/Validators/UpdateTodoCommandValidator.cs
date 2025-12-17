using CollabTask.Todo.Application.Commands;
using FluentValidation;

namespace CollabTask.Todo.Application.Validators;

/// <summary>
/// 更新 Todo 命令验证器
/// </summary>
public class UpdateTodoCommandValidator : AbstractValidator<UpdateTodoCommand>
{
    public UpdateTodoCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Todo ID不能为空");

        RuleFor(x => x.Name)
            .MaximumLength(200).WithMessage("Todo名称不能超过200个字符")
            .When(x => !string.IsNullOrEmpty(x.Name));

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("描述不能超过5000个字符")
            .When(x => x.Description != null);

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("截止日期必须大于当前时间")
            .When(x => x.DueDate.HasValue);

        RuleFor(x => x.Tags)
            .Must(tags => tags == null || tags.Count <= 10).WithMessage("标签数量不能超过10个")
            .Must(tags => tags == null || tags.All(t => !string.IsNullOrWhiteSpace(t) && t.Length <= 50))
            .WithMessage("标签不能为空且长度不能超过50个字符")
            .When(x => x.Tags != null);
    }
}
