using Microsoft.EntityFrameworkCore;
using Entities = CollabTask.Todo.Domain.Entities;

namespace CollabTask.Todo.Infrastructure.Data;

/// <summary>
/// Todo 数据库上下文
/// </summary>
public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
    }

    public DbSet<Entities.Todo> Todos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 Todo 实体
        modelBuilder.Entity<Entities.Todo>(entity =>
        {
            entity.ToTable("Todos", "Todo");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(int.MaxValue);

            entity.Property(e => e.DueDate)
                .HasColumnType("DATETIME2");

            entity.Property(e => e.Status)
                .IsRequired()
                .HasConversion<int>();

            entity.Property(e => e.Priority)
                .HasConversion<int?>(
                    v => v.HasValue ? (int?)v.Value : null,
                    v => v.HasValue ? (Entities.Priority?)v.Value : null);

            // Tags 存储为 JSON
            entity.Property(e => e.Tags)
                .HasConversion(
                    v => v == null || v.Count == 0 ? null : System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                    v => string.IsNullOrEmpty(v) ? new List<string>() : System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new List<string>())
                .HasMaxLength(int.MaxValue);

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.TeamId);

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.UpdatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            // 索引
            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_Todos_UserId");

            entity.HasIndex(e => e.Status)
                .HasDatabaseName("IX_Todos_Status");

            entity.HasIndex(e => e.DueDate)
                .HasDatabaseName("IX_Todos_DueDate");

            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_Todos_CreatedAt");

            entity.HasIndex(e => e.TeamId)
                .HasDatabaseName("IX_Todos_TeamId")
                .HasFilter("[TeamId] IS NOT NULL");

            entity.HasIndex(e => new { e.UserId, e.Status })
                .HasDatabaseName("IX_Todos_UserId_Status");

            entity.HasIndex(e => new { e.UserId, e.DueDate })
                .HasDatabaseName("IX_Todos_UserId_DueDate")
                .HasFilter("[DueDate] IS NOT NULL");
        });
    }
}
