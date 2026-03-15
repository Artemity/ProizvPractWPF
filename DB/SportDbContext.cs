using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace практикаПроиз.DB;

public partial class SportDbContext : DbContext
{
    public SportDbContext()
    {
    }

    public SportDbContext(DbContextOptions<SportDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Athlete> Athletes { get; set; }

    public virtual DbSet<AthleteSport> AthleteSports { get; set; }

    public virtual DbSet<Competition> Competitions { get; set; }

    public virtual DbSet<Result> Results { get; set; }

    public virtual DbSet<Sport> Sports { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=WIN-TNT0KK312B5\\ARTEMITY; Database = SportDB; Integrated Security=True; Encrypt = false");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Athlete>(entity =>
        {
            entity.HasKey(e => e.AthleteId).HasName("PK__Athletes__56D7B3184457075F");

            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Patronymic).HasMaxLength(50);
            entity.Property(e => e.SportRank).HasMaxLength(50);
            entity.Property(e => e.Team).HasMaxLength(100);
        });

        modelBuilder.Entity<AthleteSport>(entity =>
        {
            entity.HasKey(e => e.AthleteSportId).HasName("PK__AthleteS__0570904B762EED74");

            entity.Property(e => e.AthleteSportId).HasColumnName("AthleteSportID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.BestResult).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SportId).HasColumnName("SportID");

            entity.HasOne(d => d.Athlete).WithMany(p => p.AthleteSports)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK__AthleteSp__Athle__4222D4EF");

            entity.HasOne(d => d.Sport).WithMany(p => p.AthleteSports)
                .HasForeignKey(d => d.SportId)
                .HasConstraintName("FK__AthleteSp__Sport__4316F928");
        });

        modelBuilder.Entity<Competition>(entity =>
        {
            entity.HasKey(e => e.CompetitionId).HasName("PK__Competit__8F32F4F3321D66A7");

            entity.Property(e => e.CompetitionId).HasColumnName("CompetitionID");
            entity.Property(e => e.CompetitionDate).HasColumnType("datetime");
            entity.Property(e => e.CompetitionName).HasMaxLength(200);
            entity.Property(e => e.Location).HasMaxLength(200);
            entity.Property(e => e.SportId).HasColumnName("SportID");

            entity.HasOne(d => d.Sport).WithMany(p => p.Competitions)
                .HasForeignKey(d => d.SportId)
                .HasConstraintName("FK__Competiti__Sport__3B75D760");
        });

        modelBuilder.Entity<Result>(entity =>
        {
            entity.HasKey(e => e.ResultId).HasName("PK__Results__976902281820A519");

            entity.Property(e => e.ResultId).HasColumnName("ResultID");
            entity.Property(e => e.AthleteId).HasColumnName("AthleteID");
            entity.Property(e => e.CompetitionId).HasColumnName("CompetitionID");
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.Result1)
                .HasColumnType("decimal(10, 2)")
                .HasColumnName("Result");

            entity.HasOne(d => d.Athlete).WithMany(p => p.Results)
                .HasForeignKey(d => d.AthleteId)
                .HasConstraintName("FK__Results__Athlete__3E52440B");

            entity.HasOne(d => d.Competition).WithMany(p => p.Results)
                .HasForeignKey(d => d.CompetitionId)
                .HasConstraintName("FK__Results__Competi__3F466844");
        });

        modelBuilder.Entity<Sport>(entity =>
        {
            entity.HasKey(e => e.SportId).HasName("PK__Sports__7A41AF1CB002C5F6");

            entity.Property(e => e.SportId).HasColumnName("SportID");
            entity.Property(e => e.SportName).HasMaxLength(100);
            entity.Property(e => e.UnitOfMeasure).HasMaxLength(20);
            entity.Property(e => e.WorldRecord).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.WorldRecordHolder).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
