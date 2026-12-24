using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Domain.Enums;

public enum EmploymentType
{
    FullTime = 1,
    PartTime = 2,
    Contract = 3,
    Freelance = 4,
    Internship = 5
}

public enum RemotePreference
{
    Any = 1,
    Remote = 2,
    Hybrid = 3,
    Onsite = 4
}

public enum SkillProficiency
{
    Beginner = 1,
    Intermediate = 2,
    Advanced = 3,
    Expert = 4
}