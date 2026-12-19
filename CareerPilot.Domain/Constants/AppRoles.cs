using System;
using System.Collections.Generic;
using System.Text;

namespace CareerPilot.Domain.Constants;

public static class AppRoles
{
    public const string Candidate = "Candidate";
    public const string Administrator = "Administrator";

    public static readonly string[] All = [Candidate, Administrator];
}