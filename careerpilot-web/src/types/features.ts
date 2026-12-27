export interface PagedResult<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface JobSummary {
  id: string;
  title: string;
  companyName: string;
  location?: string | null;
  remoteType: number;
  employmentType: number;
  salaryRangeText?: string | null;
  isSaved: boolean;
  latestMatchScore?: number | null;
  discoveredAtUtc: string;
}

export interface JobRequirement {
  requiredExperienceYears?: number | null;
  requiredSkills: string[];
  preferredSkills: string[];
  responsibilities: string[];
  educationRequirements: string[];
  cloudRequirements: string[];
  frameworks: string[];
  databases: string[];
  architectureRequirements: string[];
  locationRequirement?: string | null;
  usedAI: boolean;
}

export interface JobMatchScore {
  jobPostingId: string;
  resumeId?: string | null;
  overallScore: number;
  breakdown: {
    technicalSkillsScore: number;
    experienceScore: number;
    responsibilitiesScore: number;
    educationScore: number;
    locationScore: number;
    otherRequirementsScore: number;
  };
  matchingSkills: string[];
  partiallyMatchingSkills: string[];
  missingSkills: string[];
  experienceGaps: string[];
  candidateStrengths: string[];
  suggestions: string[];
  disclaimer: string;
  calculatedAtUtc: string;
}

export interface JobDetail {
  id: string;
  title: string;
  companyName: string;
  location?: string | null;
  country?: string | null;
  remoteType: number;
  employmentType: number;
  salaryRangeText?: string | null;
  originalUrl?: string | null;
  description: string;
  isSaved: boolean;
  discoveredAtUtc: string;
  requirements?: JobRequirement | null;
  latestMatch?: JobMatchScore | null;
}

export interface ResumeVersionDetail {
  id: string;
  resumeId: string;
  jobPostingId?: string | null;
  versionNumber: number;
  versionLabel: string;
  isOriginal: boolean;
  contentText: string;
  coverLetterText?: string | null;
  changesExplanation?: string | null;
  highlightedKeywords: string[];
  usedAI: boolean;
}

export interface JobSource {
  id: string;
  name: string;
  providerKey?: string | null;
  boardTokenOrFeedUrl?: string | null;
  lastSyncedAtUtc?: string | null;
}

export interface JobSyncResult {
  sourceId: string;
  sourceName: string;
  fetchedCount: number;
  addedCount: number;
  updatedCount: number;
  expiredCount: number;
}

export interface ApplicationSummary {
  id: string;
  jobPostingId: string;
  jobTitle: string;
  companyName: string;
  status: number;
  submissionVerified: boolean;
  appliedAtUtc?: string | null;
  interviewRoundCount: number;
  createdAtUtc: string;
}

export interface ApplicationEvent {
  id: string;
  toStatus: number;
  eventTitle: string;
  notes?: string | null;
  occurredAtUtc: string;
}

export interface ApplicationApproval {
  id: string;
  actionType: string;
  instructions: string;
  status: number;
}

export interface InterviewRound {
  id: string;
  roundNumber: number;
  roundTitle: string;
  scheduledAtUtc?: string | null;
  status: number;
}

export interface ApplicationDetail {
  id: string;
  jobPostingId: string;
  jobTitle: string;
  companyName: string;
  jobUrl?: string | null;
  status: number;
  submissionVerified: boolean;
  notes?: string | null;
  events: ApplicationEvent[];
  approvals: ApplicationApproval[];
  interviewRounds: InterviewRound[];
}

export interface ResearchSource {
  id: string;
  sourceName: string;
  sourceUrl?: string | null;
  sourceType: number;
  confidenceLevel: number;
  collectedAtUtc: string;
  summary: string;
}

export interface CompanyResearch {
  id: string;
  companyId: string;
  companyName: string;
  overview?: string | null;
  industry?: string | null;
  engineeringTechStack?: string | null;
  interviewProcessSummary?: string | null;
  relevantJobRequirementsSummary?: string | null;
  completenessPercent: number;
  officialSources: ResearchSource[];
  publicExperienceSources: ResearchSource[];
  communityQuestionSources: ResearchSource[];
}

export interface InterviewQuestion {
  id: string;
  topic: string;
  category: number;
  difficulty: number;
  questionText: string;
  expectedAnswer: string;
  explanation: string;
  example?: string | null;
  followUpQuestions: string[];
  sourceClassification: number;
  isPracticed: boolean;
}

export interface StudyTopic {
  id: string;
  topicName: string;
  lessonSummary: string;
  estimatedMinutes: number;
  isCompleted: boolean;
  isWeakTopic: boolean;
  confidenceRating?: number | null;
}

export interface StudyDay {
  id: string;
  dayNumber: number;
  scheduledDate: string;
  title: string;
  targetHours: number;
  isCompleted: boolean;
  topics: StudyTopic[];
}

export interface Flashcard {
  id: string;
  topicName: string;
  frontQuestion: string;
  backAnswer: string;
  masteryLevel: number;
}

export interface CodingExercise {
  id: string;
  topicName: string;
  title: string;
  prompt: string;
  hints?: string | null;
  sampleSolution?: string | null;
  candidateSolution?: string | null;
  isCompleted: boolean;
}

export interface StudyPlanSummary {
  id: string;
  title: string;
  mode: number;
  totalDays: number;
  completionPercent: number;
  weakTopicCount: number;
}

export interface StudyPlanDetail {
  id: string;
  title: string;
  mode: number;
  totalDays: number;
  dailyStudyHours: number;
  completionPercent: number;
  weakTopics: string[];
  days: StudyDay[];
  flashcards: Flashcard[];
  codingExercises: CodingExercise[];
}

export interface InterviewEvaluation {
  overallQuestionScore: number;
  criteria: {
    technicalCorrectness: number;
    understanding: number;
    communication: number;
    problemSolving: number;
    practicalExperience: number;
    completeness: number;
    confidenceOfExplanation: number;
  };
  strengths: string[];
  weaknesses: string[];
  correctAnswerExplanation: string;
  betterSampleAnswer: string;
  followUpQuestion?: string | null;
  disclaimer: string;
}

export interface MockInterviewQuestion {
  id: string;
  questionOrder: number;
  topic: string;
  questionText: string;
  candidateAnswerText?: string | null;
  evaluation?: InterviewEvaluation | null;
}

export interface MockInterviewSession {
  id: string;
  companyName?: string | null;
  jobTitle?: string | null;
  interviewType: number;
  difficulty: number;
  status: number;
  currentQuestionIndex: number;
  totalQuestions: number;
  overallScore?: number | null;
  finalFeedbackSummary?: string | null;
  weakTopics: string[];
  currentQuestion?: MockInterviewQuestion | null;
  completedQuestions: MockInterviewQuestion[];
  disclaimer: string;
}