using CandidateManagement.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace CandidateManagement.DAL.Data;

public class CandidatesDbContext : DbContext
{
    public CandidatesDbContext(DbContextOptions<CandidatesDbContext> options)
        : base(options)
    {
    }

    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<CandidateSkill> CandidateSkills => Set<CandidateSkill>();
    public DbSet<Job> Jobs => Set<Job>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.ToTable("Candidate");
            entity.HasKey(e => e.CVNo);
            entity.Property(e => e.CVNo).ValueGeneratedOnAdd();
            entity.Property(e => e.FullName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EmailAddress).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.EmailAddress).IsUnique();
            entity.Property(e => e.WorkExperienceYear).IsRequired(false);
            entity.Property(e => e.ExpectedSalary).HasColumnType("decimal(18, 2)").IsRequired(false);
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.ToTable("Skill");
            entity.HasKey(e => e.SkillNo);
            entity.Property(e => e.SkillNo).ValueGeneratedOnAdd();
            entity.Property(e => e.SkillName).HasMaxLength(100).IsRequired();
            entity.HasIndex(e => e.SkillName).IsUnique();
        });

        modelBuilder.Entity<CandidateSkill>(entity =>
        {
            entity.ToTable("CandidateSkill");
            entity.HasKey(e => new { e.CVNo, e.SkillNo });

            entity.HasOne(cs => cs.Candidate)
                .WithMany(c => c.CandidateSkills)
                .HasForeignKey(cs => cs.CVNo)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(cs => cs.Skill)
                .WithMany(s => s.CandidateSkills)
                .HasForeignKey(cs => cs.SkillNo)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Job>(entity =>
        {
            entity.ToTable("Job");
            entity.HasKey(e => e.JobId);
            entity.Property(e => e.JobId).ValueGeneratedOnAdd();
            entity.Property(e => e.JobTitle).HasMaxLength(100).IsRequired();
            entity.Property(e => e.JobDescription).IsRequired(false);
            entity.Property(e => e.RequiredSkillId).IsRequired();
            entity.Property(e => e.RequiredExperience).IsRequired();
            entity.Property(e => e.RequiredMaxSalary).HasColumnType("decimal(18, 2)").IsRequired();

            entity.HasOne(j => j.RequiredSkill)
                .WithMany(s => s.Jobs)
                .HasForeignKey(j => j.RequiredSkillId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
