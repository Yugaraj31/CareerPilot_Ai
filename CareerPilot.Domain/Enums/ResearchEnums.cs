using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Domain.Enums;

public enum ResearchSourceType
{
    OfficialCompanyInfo = 1,
    OfficialCareers = 2,
    EngineeringBlog = 3,
    PublicCandidateExperience = 4,
    CommunityInterviewQuestion = 5,
    AIGeneratedPractice = 6
}

public enum ResearchConfidenceLevel
{
    High = 1,
    Medium = 2,
    Low = 3
}