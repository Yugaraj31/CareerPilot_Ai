using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Domain.Enums;

public enum MockInterviewType
{
    Technical = 1,
    SystemDesign = 2,
    Behavioral = 3,
    Hr = 4,
    FullStackMixed = 5
}

public enum MockInterviewStatus
{
    InProgress = 1,
    Completed = 2,
    Abandoned = 3
}