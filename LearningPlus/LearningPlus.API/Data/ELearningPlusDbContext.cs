using System;
using System.Collections.Generic;
using LearningPlus.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LearningPlus.API.Data;

public partial class ELearningPlusDbContext : DbContext
{
    public ELearningPlusDbContext(DbContextOptions<ELearningPlusDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<MstRole> MstRoles { get; set; }

    public virtual DbSet<MstUser> MstUsers { get; set; }

    public virtual DbSet<TrnRefreshToken> TrnRefreshTokens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MstRole>(entity =>
        {
            entity.Property(e => e.DtCreated).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FlagActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<MstUser>(entity =>
        {
            entity.Property(e => e.IntUserId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.DtCreated).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FlagActive).HasDefaultValue(true);

            entity.HasOne(d => d.IntRole).WithMany(p => p.MstUsers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Users_Roles");
        });

        modelBuilder.Entity<TrnRefreshToken>(entity =>
        {
            entity.Property(e => e.DtCreated).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.IntUser).WithMany(p => p.TrnRefreshTokens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RefreshTokens_Users");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
