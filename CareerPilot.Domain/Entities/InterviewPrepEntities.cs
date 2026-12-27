using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class InterviewQuestion : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public Guid? JobPostingId { get; set; }
    public Guid? CompanyId { get; set; }

    public string Topic { get; set; } = string.Empty;
    public QuestionCategory Category { get; set; }
    public QuestionDifficulty Difficulty { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string ExpectedAnswer { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public string? Example { get; set; }
    public string FollowUpQuestionsJson { get; set; } = "[]";
    public QuestionSourceClassification SourceClassification { get; set; }
    public bool IsPracticed { get; set; }
    public string? UserNotes { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public JobPosting? JobPosting { get; set; }
    public Company? Company { get; set; }
    public ICollection<QuestionSource> Sources { get; set; } = new List<QuestionSource>();
}

public class QuestionSource : BaseEntity
{
    public Guid InterviewQuestionId { get; set; }
    public string SourceName { get; set; } = string.Empty;
    public string? SourceUrl { get; set; }
    public QuestionSourceClassification SourceClassification { get; set; }
    public DateTime? ReportedAtUtc { get; set; }

    public InterviewQuestion InterviewQuestion { get; set; } = null!;
}