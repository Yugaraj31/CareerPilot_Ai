using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Domain.Enums;

public enum ApplicationStatus
{
    Saved = 1,
    Interested = 2,
    ReadyToApply = 3,
    Applied = 4,
    ApplicationReceived = 5,
    UnderReview = 6,
    Shortlisted = 7,
    Assessment = 8,
    InterviewScheduled = 9,
    InterviewCompleted = 10,
    OfferReceived = 11,
    Rejected = 12,
    Withdrawn = 13,
    NoResponse = 14
}

public enum ApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3
}

public enum InterviewRoundStatus
{
    Scheduled = 1,
    Completed = 2,
    Cancelled = 3,
    Passed = 4,
    Failed = 5
}