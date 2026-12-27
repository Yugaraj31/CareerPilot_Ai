using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class MockInterview : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? JobPostingId { get; set; }

    public MockInterviewType InterviewType { get; set; }
    public QuestionDifficulty Difficulty { get; set; }
    public MockInterviewStatus Status { get; set; } = MockInterviewStatus.InProgress;
    public int CurrentQuestionIndex { get; set; }
    public int? OverallScore { get; set; }
    public string? FinalFeedbackSummary { get; set; }
    public string WeakTopicsJson { get; set; } = "[]";
    public DateTime StartedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAtUtc { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public Company? Company { get; set; }
    public JobPosting? JobPosting { get; set; }
    public ICollection<MockInterviewQuestion> Questions { get; set; } = new List<MockInterviewQuestion>();
}

public class MockInterviewQuestion : BaseEntity
{
    public Guid MockInterviewId { get; set; }
    public int QuestionOrder { get; set; }
    public string Topic { get; set; } = string.Empty;
    public string QuestionText { get; set; } = string.Empty;
    public string IdealAnswerReference { get; set; } = string.Empty;

    public MockInterview MockInterview { get; set; } = null!;
    public CandidateAnswer? Answer { get; set; }
}

public class CandidateAnswer : BaseEntity
{
    public Guid MockInterviewQuestionId { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;

    public MockInterviewQuestion Question { get; set; } = null!;
    public InterviewEvaluation? Evaluation { get; set; }
}

public class InterviewEvaluation : BaseEntity
{
    public Guid CandidateAnswerId { get; set; }

    public int TechnicalCorrectnessScore { get; set; }
    public int UnderstandingScore { get; set; }
    public int CommunicationScore { get; set; }
    public int ProblemSolvingScore { get; set; }
    public int PracticalExperienceScore { get; set; }
    public int CompletenessScore { get; set; }
    public int ConfidenceScore { get; set; }
    public int OverallQuestionScore { get; set; }

    public string StrengthsJson { get; set; } = "[]";
    public string WeaknessesJson { get; set; } = "[]";
    public string CorrectAnswerExplanation { get; set; } = string.Empty;
    public string BetterSampleAnswer { get; set; } = string.Empty;
    public string? FollowUpQuestion { get; set; }
    public string TopicsToReviseJson { get; set; } = "[]";
    public string RecommendedExercisesJson { get; set; } = "[]";
    public bool UsedAI { get; set; }

    public CandidateAnswer CandidateAnswer { get; set; } = null!;
}