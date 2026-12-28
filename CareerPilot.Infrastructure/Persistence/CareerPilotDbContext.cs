using CareerPilot.Domain.Entities;
using CareerPilot.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using CareerPilot.Domain.Common;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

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
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<ApplicationDocument> ApplicationDocuments => Set<ApplicationDocument>();
    public DbSet<ApplicationEvent> ApplicationEvents => Set<ApplicationEvent>();
    public DbSet<ApplicationApproval> ApplicationApprovals => Set<ApplicationApproval>();
    public DbSet<RecruiterContact> RecruiterContacts => Set<RecruiterContact>();
    public DbSet<InterviewRound> InterviewRounds => Set<InterviewRound>();
    public DbSet<CompanyResearch> CompanyResearch => Set<CompanyResearch>();
    public DbSet<ResearchSource> ResearchSources => Set<ResearchSource>();
    public DbSet<InterviewQuestion> InterviewQuestions => Set<InterviewQuestion>();
    public DbSet<QuestionSource> QuestionSources => Set<QuestionSource>();
    public DbSet<StudyPlan> StudyPlans => Set<StudyPlan>();
    public DbSet<StudyDay> StudyDays => Set<StudyDay>();
    public DbSet<StudyTopic> StudyTopics => Set<StudyTopic>();
    public DbSet<StudyProgress> StudyProgress => Set<StudyProgress>();
    public DbSet<StudyNote> StudyNotes => Set<StudyNote>();
    public DbSet<Flashcard> Flashcards => Set<Flashcard>();
    public DbSet<CodingExercise> CodingExercises => Set<CodingExercise>();
    public DbSet<MockInterview> MockInterviews => Set<MockInterview>();
    public DbSet<MockInterviewQuestion> MockInterviewQuestions => Set<MockInterviewQuestion>();
    public DbSet<CandidateAnswer> CandidateAnswers => Set<CandidateAnswer>();
    public DbSet<InterviewEvaluation> InterviewEvaluations => Set<InterviewEvaluation>();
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
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        configurationBuilder.Properties<DateOnly>()
            .HaveConversion<DateOnlyToDateTimeConverter>()
            .HaveColumnType("date");
    }

    private sealed class DateOnlyToDateTimeConverter()
        : ValueConverter<DateOnly, DateTime>(
            d => d.ToDateTime(TimeOnly.MinValue),
            dt => DateOnly.FromDateTime(dt));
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
            entity.Property(s => s.ProviderKey).HasMaxLength(50);
            entity.Property(s => s.BoardTokenOrFeedUrl).HasMaxLength(400);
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

            entity.Property(j => j.ExternalJobId).HasMaxLength(150);
            entity.HasIndex(j => new { j.JobSourceId, j.ExternalJobId });
            entity.HasIndex(j => j.JobSourceId);
            entity.HasIndex(j => j.ExternalJobId);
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
        builder.Entity<JobApplication>(entity =>
        {
            entity.ToTable("JobApplications");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.PortalName).HasMaxLength(120);
            entity.Property(a => a.Notes).HasMaxLength(2000);
            entity.Property(a => a.OutcomeNotes).HasMaxLength(2000);
            entity.HasIndex(a => new { a.CandidateProfileId, a.JobPostingId }).IsUnique();
            entity.HasIndex(a => a.Status);

            entity.HasOne(a => a.CandidateProfile)
                  .WithMany()
                  .HasForeignKey(a => a.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(a => a.JobPosting)
                  .WithMany()
                  .HasForeignKey(a => a.JobPostingId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ApplicationDocument>(entity =>
        {
            entity.ToTable("ApplicationDocuments");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.DocumentType).HasMaxLength(60).IsRequired();
            entity.Property(d => d.Notes).HasMaxLength(500);

            entity.HasOne(d => d.JobApplication)
                  .WithMany(a => a.Documents)
                  .HasForeignKey(d => d.JobApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.ResumeVersion)
                  .WithMany()
                  .HasForeignKey(d => d.ResumeVersionId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<ApplicationEvent>(entity =>
        {
            entity.ToTable("ApplicationEvents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EventTitle).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.HasIndex(e => e.JobApplicationId);

            entity.HasOne(e => e.JobApplication)
                  .WithMany(a => a.Events)
                  .HasForeignKey(e => e.JobApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ApplicationApproval>(entity =>
        {
            entity.ToTable("ApplicationApprovals");
            entity.HasKey(ap => ap.Id);
            entity.Property(ap => ap.ActionType).HasMaxLength(100).IsRequired();
            entity.Property(ap => ap.Instructions).HasMaxLength(1000).IsRequired();
            entity.Property(ap => ap.Notes).HasMaxLength(1000);

            entity.HasOne(ap => ap.JobApplication)
                  .WithMany(a => a.Approvals)
                  .HasForeignKey(ap => ap.JobApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<RecruiterContact>(entity =>
        {
            entity.ToTable("RecruiterContacts");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.FullName).HasMaxLength(150).IsRequired();
            entity.Property(r => r.Email).HasMaxLength(150);
            entity.Property(r => r.Phone).HasMaxLength(30);
            entity.Property(r => r.LinkedInUrl).HasMaxLength(300);
            entity.Property(r => r.Notes).HasMaxLength(1000);

            entity.HasOne(r => r.JobApplication)
                  .WithMany(a => a.RecruiterContacts)
                  .HasForeignKey(r => r.JobApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<InterviewRound>(entity =>
        {
            entity.ToTable("InterviewRounds");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.RoundTitle).HasMaxLength(150).IsRequired();
            entity.Property(r => r.InterviewerName).HasMaxLength(150);
            entity.Property(r => r.MeetingUrl).HasMaxLength(400);
            entity.Property(r => r.FeedbackNotes).HasMaxLength(2000);

            entity.HasOne(r => r.JobApplication)
                  .WithMany(a => a.InterviewRounds)
                  .HasForeignKey(r => r.JobApplicationId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CompanyResearch>(entity =>
        {
            entity.ToTable("CompanyResearch");
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Industry).HasMaxLength(150);
            entity.HasIndex(r => r.CompanyId).IsUnique();

            entity.HasOne(r => r.Company)
                  .WithOne()
                  .HasForeignKey<CompanyResearch>(r => r.CompanyId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ResearchSource>(entity =>
        {
            entity.ToTable("ResearchSources");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.SourceName).HasMaxLength(150).IsRequired();
            entity.Property(s => s.SourceUrl).HasMaxLength(500);
            entity.Property(s => s.Summary).HasMaxLength(3000).IsRequired();
            entity.HasIndex(s => s.CompanyResearchId);

            entity.HasOne(s => s.CompanyResearch)
                  .WithMany(r => r.Sources)
                  .HasForeignKey(s => s.CompanyResearchId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<InterviewQuestion>(entity =>
        {
            entity.ToTable("InterviewQuestions");
            entity.HasKey(q => q.Id);
            entity.Property(q => q.Topic).HasMaxLength(100).IsRequired();
            entity.Property(q => q.QuestionText).HasMaxLength(2000).IsRequired();
            entity.Property(q => q.UserNotes).HasMaxLength(2000);
            entity.HasIndex(q => new { q.CandidateProfileId, q.JobPostingId });
            entity.HasIndex(q => q.Topic);

            entity.HasOne(q => q.CandidateProfile)
                  .WithMany()
                  .HasForeignKey(q => q.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(q => q.JobPosting)
                  .WithMany()
                  .HasForeignKey(q => q.JobPostingId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(q => q.Company)
                  .WithMany()
                  .HasForeignKey(q => q.CompanyId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<QuestionSource>(entity =>
        {
            entity.ToTable("QuestionSources");
            entity.HasKey(s => s.Id);
            entity.Property(s => s.SourceName).HasMaxLength(150).IsRequired();
            entity.Property(s => s.SourceUrl).HasMaxLength(500);

            entity.HasOne(s => s.InterviewQuestion)
                  .WithMany(q => q.Sources)
                  .HasForeignKey(s => s.InterviewQuestionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<StudyPlan>(entity =>
        {
            entity.ToTable("StudyPlans");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Title).HasMaxLength(200).IsRequired();
            entity.Property(p => p.DailyStudyHours).HasPrecision(4, 1);

            entity.HasOne(p => p.CandidateProfile)
                  .WithMany()
                  .HasForeignKey(p => p.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.JobPosting)
                  .WithMany()
                  .HasForeignKey(p => p.JobPostingId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<StudyDay>(entity =>
        {
            entity.ToTable("StudyDays");
            entity.HasKey(d => d.Id);
            entity.Property(d => d.Title).HasMaxLength(150).IsRequired();
            entity.Property(d => d.TargetHours).HasPrecision(4, 1);
            entity.HasIndex(d => new { d.StudyPlanId, d.DayNumber }).IsUnique();

            entity.HasOne(d => d.StudyPlan)
                  .WithMany(p => p.Days)
                  .HasForeignKey(d => d.StudyPlanId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<StudyTopic>(entity =>
        {
            entity.ToTable("StudyTopics");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.TopicName).HasMaxLength(150).IsRequired();
            entity.Property(t => t.LessonSummary).HasMaxLength(2000).IsRequired();

            entity.HasOne(t => t.StudyDay)
                  .WithMany(d => d.Topics)
                  .HasForeignKey(t => t.StudyDayId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<StudyProgress>(entity =>
        {
            entity.ToTable("StudyProgress");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.ActivitySummary).HasMaxLength(300).IsRequired();

            entity.HasOne(p => p.StudyPlan)
                  .WithMany(sp => sp.ProgressLogs)
                  .HasForeignKey(p => p.StudyPlanId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(p => p.StudyTopic)
                  .WithMany()
                  .HasForeignKey(p => p.StudyTopicId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<StudyNote>(entity =>
        {
            entity.ToTable("StudyNotes");
            entity.HasKey(n => n.Id);
            entity.Property(n => n.Title).HasMaxLength(150).IsRequired();

            entity.HasOne(n => n.StudyPlan)
                  .WithMany(p => p.Notes)
                  .HasForeignKey(n => n.StudyPlanId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(n => n.StudyTopic)
                  .WithMany()
                  .HasForeignKey(n => n.StudyTopicId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<Flashcard>(entity =>
        {
            entity.ToTable("Flashcards");
            entity.HasKey(f => f.Id);
            entity.Property(f => f.TopicName).HasMaxLength(150).IsRequired();
            entity.Property(f => f.FrontQuestion).HasMaxLength(1000).IsRequired();
            entity.Property(f => f.BackAnswer).HasMaxLength(2000).IsRequired();

            entity.HasOne(f => f.StudyPlan)
                  .WithMany(p => p.Flashcards)
                  .HasForeignKey(f => f.StudyPlanId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CodingExercise>(entity =>
        {
            entity.ToTable("CodingExercises");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TopicName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();

            entity.HasOne(e => e.StudyPlan)
                  .WithMany(p => p.CodingExercises)
                  .HasForeignKey(e => e.StudyPlanId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MockInterview>(entity =>
        {
            entity.ToTable("MockInterviews");
            entity.HasKey(m => m.Id);

            entity.HasOne(m => m.CandidateProfile)
                  .WithMany()
                  .HasForeignKey(m => m.CandidateProfileId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.Company)
                  .WithMany()
                  .HasForeignKey(m => m.CompanyId)
                  .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(m => m.JobPosting)
                  .WithMany()
                  .HasForeignKey(m => m.JobPostingId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<MockInterviewQuestion>(entity =>
        {
            entity.ToTable("MockInterviewQuestions");
            entity.HasKey(q => q.Id);
            entity.Property(q => q.Topic).HasMaxLength(120).IsRequired();
            entity.Property(q => q.QuestionText).HasMaxLength(2000).IsRequired();

            entity.HasOne(q => q.MockInterview)
                  .WithMany(m => m.Questions)
                  .HasForeignKey(q => q.MockInterviewId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CandidateAnswer>(entity =>
        {
            entity.ToTable("CandidateAnswers");
            entity.HasKey(a => a.Id);
            entity.HasIndex(a => a.MockInterviewQuestionId).IsUnique();

            entity.HasOne(a => a.Question)
                  .WithOne(q => q.Answer)
                  .HasForeignKey<CandidateAnswer>(a => a.MockInterviewQuestionId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<InterviewEvaluation>(entity =>
        {
            entity.ToTable("InterviewEvaluations");
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.CandidateAnswerId).IsUnique();

            entity.HasOne(e => e.CandidateAnswer)
                  .WithOne(a => a.Evaluation)
                  .HasForeignKey<InterviewEvaluation>(e => e.CandidateAnswerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}