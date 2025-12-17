namespace CollabTask.Identity.Domain.Interfaces;

/// <summary>
/// 密码哈希服务接口
/// </summary>
public interface IPasswordHasher
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashedPassword);
}
