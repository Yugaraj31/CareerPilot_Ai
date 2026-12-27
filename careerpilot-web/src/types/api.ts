export interface UserProfileSummary {
  userId: string;
  fullName: string;
  email: string;
  roles: string[];
}

export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
  refreshToken: string;
  refreshTokenExpiresAtUtc: string;
  user: UserProfileSummary;
}

export interface UpcomingInterview {
  applicationId: string;
  companyName: string;
  jobTitle: string;
  roundNumber: number;
  roundTitle: string;
  scheduledAtUtc?: string | null;
}

export interface InterviewReadiness {
  overallReadinessScore: number;
  technicalTopicCompletionPercent: number;
  codingExerciseCompletionPercent: number;
  averageMockInterviewScore?: number | null;
  averageResumeJobMatchScore?: number | null;
  companyResearchCompletionPercent: number;
  weakTopics: string[];
  upcomingInterviews: UpcomingInterview[];
  recommendedNextActions: string[];
  disclaimer: string;
}

export interface WeeklyActivityPoint {
  weekLabel: string;
  applicationsSubmitted: number;
  studyTopicsCompleted: number;
  mockInterviewsCompleted: number;
}

export interface AnalyticsDashboard {
  totalJobsDiscovered: number;
  savedJobsCount: number;
  applicationsSubmittedCount: number;
  shortlistedCount: number;
  interviewsScheduledCount: number;
  rejectionsCount: number;
  offersCount: number;
  appliedToShortlistedRatePercent: number;
  shortlistedToInterviewRatePercent: number;
  averageJobMatchScore?: number | null;
  overallStudyProgressPercent: number;
  weeklyActivity: WeeklyActivityPoint[];
}

export interface CandidatePreferences {
  expectedSalary?: number | null;
  salaryCurrency: string;
  noticePeriodDays?: number | null;
  preferredJobLocations?: string | null;
  preferredEmploymentType: number;
  remotePreference: number;
}

export interface CandidateSkill {
  id: string;
  name: string;
  category?: string | null;
  proficiency: number;
  yearsOfExperience?: number | null;
}

export interface CandidateExperience {
  id: string;
  companyName: string;
  jobTitle: string;
  location?: string | null;
  startDate: string;
  endDate?: string | null;
  isCurrent: boolean;
  description?: string | null;
}

export interface CandidateProfile {
  profileId: string;
  userId: string;
  fullName: string;
  email: string;
  phoneNumber?: string | null;
  location?: string | null;
  countryPreference?: string | null;
  currentJobTitle?: string | null;
  totalExperienceYears: number;
  summary?: string | null;
  portfolioUrl?: string | null;
  gitHubUrl?: string | null;
  linkedInUrl?: string | null;
  preferences: CandidatePreferences;
  skills: CandidateSkill[];
  experiences: CandidateExperience[];
}

export interface ResumeSummary {
  id: string;
  title: string;
  originalFileName: string;
  fileSizeBytes: number;
  isPrimary: boolean;
  versionCount: number;
  latestScore?: number | null;
  createdAtUtc: string;
}

export interface ResumeAnalysis {
  overallScore: number;
  summary: string;
  experienceSummary?: string | null;
  educationSummary?: string | null;
  extractedSkills: string[];
  projects: string[];
  missingInformation: string[];
  suggestions: string[];
  usedAI: boolean;
  analyzedAtUtc: string;
}

export interface ResumeDetail {
  id: string;
  title: string;
  originalFileName: string;
  contentType: string;
  fileSizeBytes: number;
  isPrimary: boolean;
  extractedText: string;
  extractedSkills: string[];
  analysis?: ResumeAnalysis | null;
  createdAtUtc: string;
}