using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Domain.Enums;

public enum JobSourceType
{
    Manual = 1,
    UserUrl = 2,
    PublicBoard = 3,
    RssFeed = 4
}

public enum JobRemoteType
{
    Unknown = 0,
    Remote = 1,
    Hybrid = 2,
    Onsite = 3
}