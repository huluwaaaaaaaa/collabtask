using Microsoft.EntityFrameworkCore;
using Entities = CollabTask.Identity.Domain.Entities;

namespace CollabTask.Identity.Infrastructure.Data;

/// <summary>
/// Identity 数据库上下文
/// </summary>
public class IdentityDbContext : DbContext
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options) : base(options)
    {
    }

    public DbSet<Entities.User> Users { get; set; }
    public DbSet<Entities.Role> Roles { get; set; }
    public DbSet<Entities.UserRole> UserRoles { get; set; }
    public DbSet<Entities.RefreshToken> RefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 配置 User 实体
        modelBuilder.Entity<Entities.User>(entity =>
        {
            entity.ToTable("Users", "Identity");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            entity.Property(e => e.Username)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.PasswordHash)
                .IsRequired()
                .HasMaxLength(int.MaxValue);

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.UpdatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.Username)
                .IsUnique()
                .HasDatabaseName("IX_Users_Username");

            entity.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email");

            entity.HasIndex(e => e.CreatedAt)
                .HasDatabaseName("IX_Users_CreatedAt");
        });

        // 配置 Role 实体
        modelBuilder.Entity<Entities.Role>(entity =>
        {
            entity.ToTable("Roles", "Identity");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Description)
                .HasMaxLength(255);

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.UpdatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasIndex(e => e.Name)
                .IsUnique()
                .HasDatabaseName("IX_Roles_Name");
        });

        // 配置 UserRole 实体
        modelBuilder.Entity<Entities.UserRole>(entity =>
        {
            entity.ToTable("UserRoles", "Identity");

            entity.HasKey(e => new { e.UserId, e.RoleId });

            entity.Property(e => e.AssignedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // 配置 RefreshToken 实体
        modelBuilder.Entity<Entities.RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens", "Identity");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWID()");

            entity.Property(e => e.UserId)
                .IsRequired();

            entity.Property(e => e.Token)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.ExpiresAt)
                .IsRequired()
                .HasColumnType("DATETIME2");

            entity.Property(e => e.CreatedAt)
                .IsRequired()
                .HasColumnType("DATETIME2")
                .HasDefaultValueSql("GETUTCDATE()");

            entity.Property(e => e.IsRevoked)
                .IsRequired()
                .HasDefaultValue(false);

            entity.Property(e => e.RevokedAt)
                .HasColumnType("DATETIME2");

            entity.HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.Token)
                .HasDatabaseName("IX_RefreshTokens_Token");

            entity.HasIndex(e => e.UserId)
                .HasDatabaseName("IX_RefreshTokens_UserId");
        });
    }
}
