using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ChatHub.Models;

public partial class ChatHubContext : DbContext
{
    public ChatHubContext()
    {
    }

    public ChatHubContext(DbContextOptions<ChatHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Admin> Admins { get; set; }

    public virtual DbSet<ChatSession> ChatSessions { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

  

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Admin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Admins__3214EC078D701079");

            entity.HasIndex(e => e.Username, "UQ__Admins__536C85E4A2FE69B5").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.PasswordHash).HasMaxLength(256);
            entity.Property(e => e.Username).HasMaxLength(100);
        });

        modelBuilder.Entity<ChatSession>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ChatSess__3214EC07205DC136");

            entity.Property(e => e.Id).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DisplayName).HasMaxLength(100);
            entity.Property(e => e.LastActivityAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.UserId).HasMaxLength(100);
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Messages__3214EC079F4B6504");

            entity.HasIndex(e => new { e.SessionId, e.SentAt }, "IDX_Messages_SessionId_SentAt").IsDescending(false, true);

            entity.Property(e => e.IsRead).HasDefaultValue(false);
            entity.Property(e => e.Sender).HasMaxLength(50);
            entity.Property(e => e.SenderName).HasMaxLength(100);
            entity.Property(e => e.SentAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Session).WithMany(p => p.Messages)
                .HasForeignKey(d => d.SessionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Messages__Sessio__403A8C7D");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
