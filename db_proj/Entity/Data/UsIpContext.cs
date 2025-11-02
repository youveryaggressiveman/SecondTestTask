using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using db_proj.Entity.Models;

namespace db_proj.Entity.Data;

public partial class UsIpContext : DbContext
{
    public UsIpContext()
    {
    }

    public UsIpContext(DbContextOptions<UsIpContext> options)
        : base(options)
    {
    }

    public virtual DbSet<IpInfo> IpInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=Overlord\\SQLEXPRESS;Database=us_ip;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IpInfo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__ip_info__3213E83F728BA9B9");

            entity.ToTable("ip_info");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.City)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("city");
            entity.Property(e => e.Continent)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("continent");
            entity.Property(e => e.ContinentCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("continent_code");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("country");
            entity.Property(e => e.CountryCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("country_code");
            entity.Property(e => e.Network)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("network");
            entity.Property(e => e.State)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("state");
            entity.Property(e => e.StateCode)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("state_code");
            entity.Property(e => e.IpStart)
                .HasColumnType("decimal(38,0)")
                .HasColumnName("ip_start"); ;
            entity.Property(e => e.IpEnd)
                .HasColumnType("decimal(38,0)")
                .HasColumnName("ip_end"); ;
            entity.Property(e => e.IpVersion)
                .HasColumnName("ip_version"); ;
            entity.HasIndex(e => new { e.IpVersion, e.IpStart, e.IpEnd });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
