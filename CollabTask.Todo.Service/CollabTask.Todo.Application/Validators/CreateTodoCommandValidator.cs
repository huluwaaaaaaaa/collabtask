using CollabTask.Todo.Application.Commands;
using FluentValidation;

namespace CollabTask.Todo.Application.Validators;

/// <summary>
/// 创建 Todo 命令验证器
/// </summary>
public class CreateTodoCommandValidator : AbstractValidator<CreateTodoCommand>
{
    public CreateTodoCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Todo名称不能为空")
            .MaximumLength(200).WithMessage("Todo名称不能超过200个字符");

        RuleFor(x => x.Description)
            .MaximumLength(5000).WithMessage("描述不能超过5000个字符")
            .When(x => !string.IsNullOrEmpty(x.Description));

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
