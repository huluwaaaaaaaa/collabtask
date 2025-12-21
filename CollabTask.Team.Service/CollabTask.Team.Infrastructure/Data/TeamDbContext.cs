using Microsoft.EntityFrameworkCore;
using Entities = CollabTask.Team.Domain.Entities;
using Enums = CollabTask.Team.Domain.Enums;

namespace CollabTask.Team.Infrastructure.Data;

/// <summary>
/// 团队数据库上下文
/// </summary>
public class TeamDbContext : DbContext
{
    public TeamDbContext(DbContextOptions<TeamDbContext> options) : base(options)
    {
    }

    public DbSet<Entities.Team> Teams { get; set; }
    public DbSet<Entities.TeamMember> TeamMembers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 Team 实体
        modelBuilder.Entity<Entities.Team>(entity =>
        {
            entity.ToTable("Teams", "Team");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasMaxLength(int.MaxValue);

            entity.Property(e => e.OwnerId)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.UpdatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            // 索引
            entity.HasIndex(e => e.OwnerId)
                .HasDatabaseName("IX_Teams_OwnerId");

            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_Teams_CreatedAt");

            // 关系
            entity.HasMany(e => e.Members)
                .WithOne()
                .HasForeignKey(m => m.TeamId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 配置 TeamMember 实体
        modelBuilder.Entity<Entities.TeamMember>(entity =>
        {
            entity.ToTable("TeamMembers", "Team");

            entity.HasKey(e => new { e.TeamId, e.UserId });

            entity.Property(e => e.TeamId)
                .IsRequired();

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.Role)
                .IsRequired()
                .HasMaxLength(20)
                .HasConversion<string>(
                    v => v.ToString(),
                    v => Enum.Parse<Enums.TeamMemberRole>(v));

            entity.Property(e => e.JoinedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            // 索引
            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_TeamMembers_UserId");

            entity.HasIndex(e => e.Role)
                .HasDatabaseName("IX_TeamMembers_Role");
        });
    }
}
