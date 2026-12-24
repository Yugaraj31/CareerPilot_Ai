using CareerPilot.Domain.Entities;
using CareerPilot.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Domain.Common;

namespace CareerPilot.Infrastructure.Persistence;

public class CareerPilotDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public CareerPilotDbContext(DbContextOptions<CareerPilotDbContext> options)
        : base(options)
    {
    }

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<CandidateProfile> CandidateProfiles => Set<CandidateProfile>();
    public DbSet<CandidatePreferences> CandidatePreferences => Set<CandidatePreferences>();
    public DbSet<CandidateSkill> CandidateSkills => Set<CandidateSkill>();
    public DbSet<CandidateExperience> CandidateExperiences => Set<CandidateExperience>();
    public DbSet<CandidateEducation> CandidateEducation => Set<CandidateEducation>();
    public DbSet<CandidateCertification> CandidateCertifications => Set<CandidateCertification>();
    public DbSet<Resume> Resumes => Set<Resume>();
    public DbSet<ResumeVersion> ResumeVersions => Set<ResumeVersion>();
    public DbSet<ResumeSkill> ResumeSkills => Set<ResumeSkill>();
    public DbSet<ResumeAnalysis> ResumeAnalysis => Set<ResumeAnalysis>();
    public DbSet<JobSource> JobSources => Set<JobSource>();
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<JobRequirement> JobRequirements => Set<JobRequirement>();
    public DbSet<JobMatchScore> JobMatchScores => Set<JobMatchScore>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAtUtc = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = utcNow;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(u => u.FullName).HasMaxLength(150).IsRequired();
            entity.Property(u => u.NormalizedUserName).HasMaxLength(128);
            entity.Property(u => u.NormalizedEmail).HasMaxLength(128);
        });

        builder.Entity<IdentityRole<Guid>>(entity =>
        {
            entity.ToTable("Roles");
            entity.Property(r => r.NormalizedName).HasMaxLength(128);
        });

        builder.Entity<IdentityUserRole<Guid>>().ToTable("UserRoles");
        builder.Entity<IdentityUserClaim<Guid>>().ToTable("UserClaims");

        builder.Entity<IdentityUserLogin<Guid>>(entity =>
        {
            entity.ToTable("UserLogins");
            entity.Property(l => l.LoginProvider).HasMaxLength(128);
            entity.Property(l => l.ProviderKey).HasMaxLength(128);
        });

        builder.Entity<IdentityUserToken<Guid>>(entity =>
        {
            entity.ToTable("UserTokens");
            entity.Property(t => t.LoginProvider).HasMaxLength(128);
            entity.Property(t => t.Name).HasMaxLength(128);
        });

        builder.Entity<IdentityRoleClaim<Guid>>().ToTable("RoleClaims");

        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("RefreshTokens");
            entity.HasKey(rt => rt.Id);

            entity.Property(rt => rt.TokenHash).HasMaxLength(128).IsRequired();
            entity.Property(rt => rt.ReplacedByTokenHash).HasMaxLength(128);
            entity.Property(rt => rt.CreatedByIp).HasMaxLength(64);

            entity.HasIndex(rt => rt.TokenHash).IsUnique();
            entity.HasIndex(rt => rt.UserId);

            entity.HasOne(rt => rt.User)
                  .WithMany(u => u.RefreshTokens)
                  .HasForeignKey(rt => rt.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<JobSource>(entity =>
        {
            entity.ToTable("JobSources");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
            entity.Property(s => s.BaseUrl).HasMaxLength(300);
            entity.HasIndex(s => s.Name).IsUnique();
        });

        builder.Entity<Company>(entity =>
        {
            entity.ToTable("Companies");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).HasMaxLength(150).IsRequired();
            entity.Property(c => c.NormalizedName).HasMaxLength(150).IsRequired();
            entity.Property(c => c.WebsiteUrl).HasMaxLength(300);
            entity.Property(c => c.Industry).HasMaxLength(120);
            entity.HasIndex(c => c.NormalizedName).IsUnique();
        });

        builder.Entity<JobPosting>(entity =>
        {
            entity.ToTable("JobPostings");
            entity.HasKey(j => j.Id);
            entity.Property(j => j.Title).HasMaxLength(200).IsRequired();
            entity.Property(j => j.Description).IsRequired();
            entity.Property(j => j.Location).HasMaxLength(150);
            entity.Property(j => j.Country).HasMaxLength(100);
            entity.Property(j => j.SalaryRangeText).HasMaxLength(120);
            entity.Property(j => j.OriginalUrl).HasMaxLength(500);
            entity.Property(j => j.ContentHash).HasMaxLength(128).IsRequired();

            entity.HasIndex(j => j.ContentHash);
            entity.HasIndex(j => j.DiscoveredAtUtc);

            entity.HasOne(j => j.Company)
                  .WithMany(c => c.JobPostings)
                  .HasForeignKey(j => j.CompanyId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(j => j.JobSource)
                  .WithMany()
                  .HasForeignKey(j => j.JobSourceId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<JobRequirement>(entity =>
        {
            entity.ToTable("JobRequirements");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.RequiredExperienceYears).HasPrecision(4, 1);
            entity.Property(r => r.LocationRequirement).HasMaxLength(200);
            entity.HasIndex(r => r.JobPostingId).IsUnique();

            entity.HasOne(r => r.JobPosting)
                  .WithOne(j => j.Requirement)
                  .HasForeignKey<JobRequirement>(r => r.JobPostingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<JobMatchScore>(entity =>
        {
            entity.ToTable("JobMatchScores");
            entity.HasKey(m => m.Id);
            entity.HasIndex(m => new { m.CandidateProfileId, m.JobPostingId }).IsUnique();

            entity.HasOne(m => m.CandidateProfile)
                  .WithMany()
                  .HasForeignKey(m => m.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.JobPosting)
                  .WithMany()
                  .HasForeignKey(m => m.JobPostingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SavedJob>(entity =>
        {
            entity.ToTable("SavedJobs");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Notes).HasMaxLength(1000);
            entity.HasIndex(s => new { s.CandidateProfileId, s.JobPostingId }).IsUnique();

            entity.HasOne(s => s.CandidateProfile)
                  .WithMany()
                  .HasForeignKey(s => s.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(s => s.JobPosting)
                  .WithMany()
                  .HasForeignKey(s => s.JobPostingId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CandidateProfile>(entity =>
        {
            entity.ToTable("CandidateProfiles");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.PhoneNumber).HasMaxLength(30);
            entity.Property(p => p.Location).HasMaxLength(150);
            entity.Property(p => p.CountryPreference).HasMaxLength(100);
            entity.Property(p => p.CurrentJobTitle).HasMaxLength(150);
            entity.Property(p => p.TotalExperienceYears).HasPrecision(4, 1);
            entity.Property(p => p.Summary).HasMaxLength(2000);
            entity.Property(p => p.PortfolioUrl).HasMaxLength(300);
            entity.Property(p => p.GitHubUrl).HasMaxLength(300);
            entity.Property(p => p.LinkedInUrl).HasMaxLength(300);

            entity.HasIndex(p => p.UserId).IsUnique();
            entity.HasOne<ApplicationUser>()
                  .WithOne()
                  .HasForeignKey<CandidateProfile>(p => p.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CandidatePreferences>(entity =>
        {
            entity.ToTable("CandidatePreferences");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.ExpectedSalary).HasPrecision(12, 2);
            entity.Property(p => p.SalaryCurrency).HasMaxLength(10).IsRequired();
            entity.Property(p => p.PreferredJobLocations).HasMaxLength(300);
            entity.HasIndex(p => p.CandidateProfileId).IsUnique();

            entity.HasOne(p => p.CandidateProfile)
                  .WithOne(cp => cp.Preferences)
                  .HasForeignKey<CandidatePreferences>(p => p.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CandidateSkill>(entity =>
        {
            entity.ToTable("CandidateSkills");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
            entity.Property(s => s.Category).HasMaxLength(80);
            entity.Property(s => s.YearsOfExperience).HasPrecision(4, 1);
            entity.HasIndex(s => new { s.CandidateProfileId, s.Name }).IsUnique();

            entity.HasOne(s => s.CandidateProfile)
                  .WithMany(cp => cp.Skills)
                  .HasForeignKey(s => s.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CandidateExperience>(entity =>
        {
            entity.ToTable("CandidateExperiences");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.CompanyName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.JobTitle).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Location).HasMaxLength(150);
            entity.Property(e => e.Description).HasMaxLength(3000);
            entity.HasIndex(e => e.CandidateProfileId);

            entity.HasOne(e => e.CandidateProfile)
                  .WithMany(cp => cp.Experiences)
                  .HasForeignKey(e => e.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CandidateEducation>(entity =>
        {
            entity.ToTable("CandidateEducation");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Institution).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Degree).HasMaxLength(150).IsRequired();
            entity.Property(e => e.FieldOfStudy).HasMaxLength(150);
            entity.Property(e => e.Grade).HasMaxLength(50);
            entity.HasIndex(e => e.CandidateProfileId);

            entity.HasOne(e => e.CandidateProfile)
                  .WithMany(cp => cp.Education)
                  .HasForeignKey(e => e.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CandidateCertification>(entity =>
        {
            entity.ToTable("CandidateCertifications");
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).HasMaxLength(200).IsRequired();
            entity.Property(c => c.IssuingOrganization).HasMaxLength(150).IsRequired();
            entity.Property(c => c.CredentialId).HasMaxLength(120);
            entity.Property(c => c.CredentialUrl).HasMaxLength(300);
            entity.HasIndex(c => c.CandidateProfileId);

            entity.HasOne(c => c.CandidateProfile)
                  .WithMany(cp => cp.Certifications)
                  .HasForeignKey(c => c.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
        builder.Entity<Resume>(entity =>
        {
            entity.ToTable("Resumes");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Title).HasMaxLength(150).IsRequired();
            entity.Property(r => r.OriginalFileName).HasMaxLength(255).IsRequired();
            entity.Property(r => r.StoredFilePath).HasMaxLength(300).IsRequired();
            entity.Property(r => r.ContentType).HasMaxLength(120).IsRequired();
            entity.Property(r => r.ExtractedText).IsRequired();
            entity.HasIndex(r => r.CandidateProfileId);

            entity.HasOne(r => r.CandidateProfile)
                  .WithMany()
                  .HasForeignKey(r => r.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ResumeVersion>(entity =>
        {
            entity.ToTable("ResumeVersions");
            entity.HasKey(v => v.Id);
            entity.Property(v => v.VersionLabel).HasMaxLength(150).IsRequired();
            entity.Property(v => v.ContentText).IsRequired();
            entity.HasIndex(v => new { v.ResumeId, v.VersionNumber }).IsUnique();

            entity.HasOne(v => v.Resume)
                  .WithMany(r => r.Versions)
                  .HasForeignKey(v => v.ResumeId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(v => v.JobPosting)
                  .WithMany()
                  .HasForeignKey(v => v.JobPostingId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<ResumeSkill>(entity =>
        {
            entity.ToTable("ResumeSkills");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.SkillName).HasMaxLength(100).IsRequired();
            entity.Property(s => s.Category).HasMaxLength(80);
            entity.HasIndex(s => new { s.ResumeId, s.SkillName }).IsUnique();

            entity.HasOne(s => s.Resume)
                  .WithMany(r => r.Skills)
                  .HasForeignKey(s => s.ResumeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ResumeAnalysis>(entity =>
        {
            entity.ToTable("ResumeAnalysis");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Summary).HasMaxLength(2000).IsRequired();
            entity.Property(a => a.ExperienceSummary).HasMaxLength(2000);
            entity.Property(a => a.EducationSummary).HasMaxLength(1000);
            entity.HasIndex(a => a.ResumeId).IsUnique();

            entity.HasOne(a => a.Resume)
                  .WithOne(r => r.Analysis)
                  .HasForeignKey<ResumeAnalysis>(a => a.ResumeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}