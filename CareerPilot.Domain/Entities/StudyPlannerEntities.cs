using CareerPilot.Domain.Common;
using CareerPilot.Domain.Enums;

namespace CareerPilot.Domain.Entities;

public class StudyPlan : BaseEntity
{
    public Guid CandidateProfileId { get; set; }
    public Guid? JobPostingId { get; set; }

    public string Title { get; set; } = string.Empty;
    public StudyPlanMode Mode { get; set; }
    public int TotalDays { get; set; }
    public decimal DailyStudyHours { get; set; } = 2.0m;
    public DateTime? InterviewDateUtc { get; set; }
    public int CompletionPercent { get; set; }

    public CandidateProfile CandidateProfile { get; set; } = null!;
    public JobPosting? JobPosting { get; set; }
    public ICollection<StudyDay> Days { get; set; } = new List<StudyDay>();
    public ICollection<StudyNote> Notes { get; set; } = new List<StudyNote>();
    public ICollection<Flashcard> Flashcards { get; set; } = new List<Flashcard>();
    public ICollection<CodingExercise> CodingExercises { get; set; } = new List<CodingExercise>();
    public ICollection<StudyProgress> ProgressLogs { get; set; } = new List<StudyProgress>();
}

public class StudyDay : BaseEntity
{
    public Guid StudyPlanId { get; set; }
    public int DayNumber { get; set; }
    public DateOnly ScheduledDate { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal TargetHours { get; set; }
    public bool IsCompleted { get; set; }

    public StudyPlan StudyPlan { get; set; } = null!;
    public ICollection<StudyTopic> Topics { get; set; } = new List<StudyTopic>();
}

public class StudyTopic : BaseEntity
{
    public Guid StudyDayId { get; set; }
    public string TopicName { get; set; } = string.Empty;
    public string LessonSummary { get; set; } = string.Empty;
    public int EstimatedMinutes { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsWeakTopic { get; set; }
    public int? ConfidenceRating { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
    public DateTime? NextRevisionAtUtc { get; set; }

    public StudyDay StudyDay { get; set; } = null!;
}

public class StudyProgress : BaseEntity
{
    public Guid StudyPlanId { get; set; }
    public Guid? StudyTopicId { get; set; }
    public string ActivitySummary { get; set; } = string.Empty;
    public int MinutesSpent { get; set; }
    public DateTime RecordedAtUtc { get; set; } = DateTime.UtcNow;

    public StudyPlan StudyPlan { get; set; } = null!;
    public StudyTopic? StudyTopic { get; set; }
}

public class StudyNote : BaseEntity
{
    public Guid StudyPlanId { get; set; }
    public Guid? StudyTopicId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;

    public StudyPlan StudyPlan { get; set; } = null!;
    public StudyTopic? StudyTopic { get; set; }
}

public class Flashcard : BaseEntity
{
    public Guid StudyPlanId { get; set; }
    public string TopicName { get; set; } = string.Empty;
    public string FrontQuestion { get; set; } = string.Empty;
    public string BackAnswer { get; set; } = string.Empty;
    public int MasteryLevel { get; set; } // 0-5
    public DateTime? NextReviewAtUtc { get; set; }

    public StudyPlan StudyPlan { get; set; } = null!;
}

public class CodingExercise : BaseEntity
{
    public Guid StudyPlanId { get; set; }
    public string TopicName { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public QuestionDifficulty Difficulty { get; set; } = QuestionDifficulty.Intermediate;
    public string Prompt { get; set; } = string.Empty;
    public string? Hints { get; set; }
    public string? SampleSolution { get; set; }
    public string? CandidateSolution { get; set; }
    public bool IsCompleted { get; set; }

    public StudyPlan StudyPlan { get; set; } = null!;
}