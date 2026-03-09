using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace DecisionApp.API.Data;

public partial class DecisionAppContext : DbContext
{
    public DecisionAppContext()
    {
    }

    public DecisionAppContext(DbContextOptions<DecisionAppContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Decision> Decisions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserChoice> UserChoices { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Decision>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Decision__3214EC07685548CD");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Description)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.MinBudget).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07F2A1A3D7");

            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        modelBuilder.Entity<UserChoice>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserChoi__3214EC07D6A06DE0");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.Mood)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Weather)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.Decision).WithMany(p => p.UserChoices)
                .HasForeignKey(d => d.DecisionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserChoic__Decis__4F7CD00D");

            entity.HasOne(d => d.User).WithMany(p => p.UserChoices)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UserChoic__UserI__4E88ABD4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
