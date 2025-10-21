using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ReportsManagement.Models;

namespace ReportsManagement.Data;

public partial class RepoDbContext : DbContext
{
    public RepoDbContext()
    {
    }

    public RepoDbContext(DbContextOptions<RepoDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Report> Reports { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=ReportsManagementDB;Trusted_Connection=true;TrustServerCertificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Report>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Reports__3214EC074B9187A4");

            entity.HasIndex(e => e.UserId, "IX_Reports_UserId");

            entity.Property(e => e.ClientAddress).HasMaxLength(500);
            entity.Property(e => e.ClientContact).HasMaxLength(100);
            entity.Property(e => e.ClientName).HasMaxLength(200);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.DeviceEquipmentName).HasMaxLength(200);
            entity.Property(e => e.FilePpmreports).HasColumnName("FilePPMReports");
            entity.Property(e => e.ManufacturerName).HasMaxLength(100);
            entity.Property(e => e.ManufacturerSno).HasMaxLength(100);
            entity.Property(e => e.Model).HasMaxLength(100);
            entity.Property(e => e.Ppm).HasColumnName("PPM");
            entity.Property(e => e.Ppmschedule)
                .HasMaxLength(500)
                .HasColumnName("PPMSchedule");

            entity.HasOne(d => d.User).WithMany(p => p.Reports).HasForeignKey(d => d.UserId);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC07C31C1963");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D105348D0D7D85").IsUnique();

            entity.HasIndex(e => e.UserName, "UQ__Users__C9F28456DC256109").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.PasswordHash).HasMaxLength(255);
            entity.Property(e => e.PasswordSalt).HasMaxLength(128);
            entity.Property(e => e.UserName).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
