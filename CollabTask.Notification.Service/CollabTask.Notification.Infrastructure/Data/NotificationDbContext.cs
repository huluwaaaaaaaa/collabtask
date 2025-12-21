using Microsoft.EntityFrameworkCore;
using Entities = CollabTask.Notification.Domain.Entities;

namespace CollabTask.Notification.Infrastructure.Data;

/// <summary>
/// 通知数据库上下文
/// </summary>
public class NotificationDbContext : DbContext
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
    {
    }

    public DbSet<Entities.Notification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 Notification 实体
        modelBuilder.Entity<Entities.Notification>(entity =>
        {
            entity.ToTable("Notifications", "Notification");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Message)
                .IsRequired()
                .HasMaxLength(int.MaxValue);

            entity.Property(e => e.Type)
                .IsRequired()
                .HasMaxLength(50)
                .HasConversion<string>(
                    v => v.ToString(),
                    v => Enum.Parse<Entities.NotificationType>(v));

            entity.Property(e => e.IsRead)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.ReadAt)
                .HasColumnType("DATETIME2");

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            // 索引
            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_Notifications_UserId");

            entity.HasIndex(e => e.IsRead)
                .HasDatabaseName("IX_Notifications_IsRead");

            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_Notifications_CreatedAt");

            entity.HasIndex(e => new { e.UserId, e.IsRead })
                .HasDatabaseName("IX_Notifications_UserId_IsRead");
        });
    }
}
