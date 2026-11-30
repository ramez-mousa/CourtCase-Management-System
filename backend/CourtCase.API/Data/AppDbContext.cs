using CourtCase.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CourtCase.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<CrimeCategory> CrimeCategories => Set<CrimeCategory>();
    public DbSet<Lawyer> Lawyers => Set<Lawyer>();
    public DbSet<Judge> Judges => Set<Judge>();
    public DbSet<CaseFile> Cases => Set<CaseFile>();
    public DbSet<CaseCommittee> CaseCommittees => Set<CaseCommittee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CrimeCategory>(entity =>
        {
            entity.ToTable("CrimeCategories");
            entity.HasKey(e => e.CategoryId);
            entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(150);
            entity.HasIndex(e => e.CategoryName).IsUnique();
        });

        modelBuilder.Entity<Lawyer>(entity =>
        {
            entity.ToTable("Lawyers");
            entity.HasKey(e => e.LawyerId);
            entity.Property(e => e.LawyerCode).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.LawyerCode).IsUnique();
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.CountryCode).IsRequired().HasMaxLength(10);
            entity.Property(e => e.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<Judge>(entity =>
        {
            entity.ToTable("Judges");
            entity.HasKey(e => e.JudgeId);
            entity.Property(e => e.JudgeCode).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.JudgeCode).IsUnique();
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.PasswordHash).IsRequired();
        });

        modelBuilder.Entity<CaseFile>(entity =>
        {
            entity.ToTable("Cases");
            entity.HasKey(e => e.CaseId);
            entity.Property(e => e.CaseNumber).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.CaseNumber).IsUnique();
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired();

            entity.HasOne(e => e.Category)
                  .WithMany(c => c.Cases)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Lawyer)
                  .WithMany(l => l.Cases)
                  .HasForeignKey(e => e.LawyerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CaseCommittee>(entity =>
        {
            entity.ToTable("CaseCommittees");
            entity.HasKey(e => new { e.CaseId, e.JudgeId });

            entity.HasOne(e => e.Case)
                  .WithMany(c => c.CommitteeMembers)
                  .HasForeignKey(e => e.CaseId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Judge)
                  .WithMany(j => j.CommitteeAssignments)
                  .HasForeignKey(e => e.JudgeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}