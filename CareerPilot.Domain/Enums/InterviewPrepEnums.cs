using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Domain.Enums;

public enum QuestionDifficulty
{
    Basic = 1,
    Intermediate = 2,
    Advanced = 3
}

public enum QuestionCategory
{
    Technical = 1,
    ScenarioBased = 2,
    Debugging = 3,
    Coding = 4,
    Sql = 5,
    Architecture = 6,
    SystemDesign = 7,
    Hr = 8,
    Behavioral = 9,
    StarFormat = 10
}

public enum QuestionSourceClassification
{
    AIGeneratedPractice = 1,
    CuratedBaselinePractice = 2,
    CommunityReported = 3,
    CandidateExperience = 4
}