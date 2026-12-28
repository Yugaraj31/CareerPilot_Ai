import { apiClient } from "./client";
import type {
  ApplicationApproval,
  ApplicationDetail,
  ApplicationSummary,
  CodingExercise,
  CompanyResearch,
  Flashcard,
  InterviewQuestion,
  JobDetail,
  JobMatchScore,
  JobSource,
  JobSummary,
  JobSyncResult,
  MockInterviewSession,
  PagedResult,
  ResumeVersionDetail,
  StudyPlanDetail,
  StudyPlanSummary,
} from "../types/features";

export const jobsApi = {
  list: async (
    search?: string,
    savedOnly = false,
  ): Promise<PagedResult<JobSummary>> => {
    const { data } = await apiClient.get<PagedResult<JobSummary>>("/api/Jobs", {
      params: { search: search || undefined, savedOnly, page: 1, pageSize: 25 },
    });
    return data;
  },
  getMorningPicks: async (): Promise<JobSummary[]> =>
    (
      await apiClient.get<JobSummary[]>("/api/Jobs/morning-picks", {
        params: { limit: 6 },
      })
    ).data,
  getById: async (id: string): Promise<JobDetail> =>
    (await apiClient.get<JobDetail>(`/api/Jobs/${id}`)).data,
  create: async (payload: {
    companyName: string;
    title: string;
    description: string;
    location?: string;
    remoteType: number;
    employmentType: number;
    originalUrl?: string;
  }): Promise<JobDetail> =>
    (await apiClient.post<JobDetail>("/api/Jobs", payload)).data,
  calculateMatch: async (id: string): Promise<JobMatchScore> =>
    (await apiClient.post<JobMatchScore>(`/api/Jobs/${id}/match`, {})).data,
  toggleSave: async (id: string, currentlySaved: boolean): Promise<void> => {
    if (currentlySaved) await apiClient.delete(`/api/Jobs/${id}/save`);
    else await apiClient.post(`/api/Jobs/${id}/save`, {});
  },
  listSources: async (): Promise<JobSource[]> =>
    (await apiClient.get<JobSource[]>("/api/Discovery/sources")).data,
  createSource: async (payload: {
    name: string;
    providerKey: string;
    boardTokenOrFeedUrl: string;
  }): Promise<JobSource> =>
    (await apiClient.post<JobSource>("/api/Discovery/sources", payload)).data,
  syncSource: async (sourceId: string): Promise<JobSyncResult> =>
    (await apiClient.post<JobSyncResult>(`/api/Discovery/sync/${sourceId}`))
      .data,
  tailorResume: async (
    resumeId: string,
    jobPostingId: string,
  ): Promise<ResumeVersionDetail> =>
    (
      await apiClient.post<ResumeVersionDetail>(
        `/api/Resumes/${resumeId}/tailor`,
        { jobPostingId },
      )
    ).data,
  downloadExport: async (
    resumeId: string,
    versionId: string,
    format: "pdf" | "docx",
    fileName: string,
  ): Promise<void> => {
    const response = await apiClient.get(
      `/api/Resumes/${resumeId}/versions/${versionId}/export/${format}`,
      {
        params: { includeCoverLetter: true },
        responseType: "blob",
      },
    );
    const url = window.URL.createObjectURL(new Blob([response.data]));
    const link = document.createElement("a");
    link.href = url;
    link.setAttribute("download", `${fileName}.${format}`);
    document.body.appendChild(link);
    link.click();
    link.remove();
    window.URL.revokeObjectURL(url);
  },
};

export const applicationsApi = {
  list: async (): Promise<PagedResult<ApplicationSummary>> =>
    (
      await apiClient.get<PagedResult<ApplicationSummary>>(
        "/api/Applications",
        { params: { page: 1, pageSize: 30 } },
      )
    ).data,
  getById: async (id: string): Promise<ApplicationDetail> =>
    (await apiClient.get<ApplicationDetail>(`/api/Applications/${id}`)).data,
  create: async (payload: {
    jobPostingId: string;
    initialStatus: number;
    portalName?: string;
    notes?: string;
  }): Promise<ApplicationDetail> =>
    (await apiClient.post<ApplicationDetail>("/api/Applications", payload))
      .data,
  updateStatus: async (
    id: string,
    payload: { status: number; submissionVerified: boolean; notes?: string },
  ): Promise<ApplicationDetail> =>
    (
      await apiClient.patch<ApplicationDetail>(
        `/api/Applications/${id}/status`,
        payload,
      )
    ).data,
  requestApproval: async (id: string): Promise<ApplicationApproval> =>
    (
      await apiClient.post<ApplicationApproval>(
        `/api/Applications/${id}/approval-request`,
        { actionType: "ManualSubmissionConfirmation" },
      )
    ).data,
  decideApproval: async (
    id: string,
    approvalId: string,
    approved: boolean,
  ): Promise<ApplicationApproval> =>
    (
      await apiClient.post<ApplicationApproval>(
        `/api/Applications/${id}/approvals/${approvalId}/decide`,
        {
          approved,
          submissionVerified: approved,
        },
      )
    ).data,
};

export const companyResearchApi = {
  fromApplication: async (applicationId: string): Promise<CompanyResearch> =>
    (
      await apiClient.post<CompanyResearch>(
        `/api/companies/research-from-application/${applicationId}`,
      )
    ).data,
  addSource: async (
    companyId: string,
    payload: {
      sourceName: string;
      sourceUrl?: string;
      sourceType: number;
      confidenceLevel: number;
      summary?: string;
      fetchFromUrl: boolean;
    },
  ) =>
    (await apiClient.post(`/api/companies/${companyId}/sources`, payload)).data,
  synthesize: async (companyId: string): Promise<CompanyResearch> =>
    (
      await apiClient.post<CompanyResearch>(
        `/api/companies/${companyId}/research/synthesize`,
      )
    ).data,
};

export const interviewPrepApi = {
  list: async (topic?: string): Promise<PagedResult<InterviewQuestion>> =>
    (
      await apiClient.get<PagedResult<InterviewQuestion>>(
        "/api/interview-prep/questions",
        {
          params: { topic: topic || undefined, page: 1, pageSize: 30 },
        },
      )
    ).data,
  generate: async (
    jobPostingId: string,
    difficulty?: number,
  ): Promise<{ generatedCount: number }> =>
    (
      await apiClient.post<{ generatedCount: number }>(
        "/api/interview-prep/generate",
        {
          jobPostingId,
          difficulty: difficulty || null,
          maxQuestions: 8,
        },
      )
    ).data,
  togglePracticed: async (
    id: string,
    isPracticed: boolean,
  ): Promise<InterviewQuestion> =>
    (
      await apiClient.patch<InterviewQuestion>(
        `/api/interview-prep/questions/${id}/practice`,
        { isPracticed },
      )
    ).data,
};

export const studyPlannerApi = {
  list: async (): Promise<StudyPlanSummary[]> =>
    (await apiClient.get<StudyPlanSummary[]>("/api/study-plans")).data,
  getById: async (id: string): Promise<StudyPlanDetail> =>
    (await apiClient.get<StudyPlanDetail>(`/api/study-plans/${id}`)).data,
  generate: async (payload: {
    jobPostingId?: string;
    mode: number;
    dailyStudyHours: number;
  }): Promise<StudyPlanDetail> =>
    (
      await apiClient.post<StudyPlanDetail>(
        "/api/study-plans/generate",
        payload,
      )
    ).data,
  updateTopic: async (
    planId: string,
    topicId: string,
    isCompleted: boolean,
    isWeakTopic: boolean,
  ): Promise<StudyPlanDetail> =>
    (
      await apiClient.patch<StudyPlanDetail>(
        `/api/study-plans/${planId}/topics/${topicId}`,
        {
          isCompleted,
          isWeakTopic,
          minutesSpent: isCompleted ? 30 : 0,
        },
      )
    ).data,
  updateFlashcard: async (
    planId: string,
    cardId: string,
    masteryLevel: number,
  ): Promise<Flashcard> =>
    (
      await apiClient.patch<Flashcard>(
        `/api/study-plans/${planId}/flashcards/${cardId}`,
        { masteryLevel },
      )
    ).data,
  updateExercise: async (
    planId: string,
    exId: string,
    candidateSolution: string,
    isCompleted: boolean,
  ): Promise<CodingExercise> =>
    (
      await apiClient.patch<CodingExercise>(
        `/api/study-plans/${planId}/exercises/${exId}`,
        { candidateSolution, isCompleted },
      )
    ).data,
};

export const mockInterviewApi = {
  list: async (): Promise<
    {
      id: string;
      jobTitle?: string | null;
      status: number;
      overallScore?: number | null;
    }[]
  > => (await apiClient.get("/api/mock-interviews")).data,
  getById: async (id: string): Promise<MockInterviewSession> =>
    (await apiClient.get<MockInterviewSession>(`/api/mock-interviews/${id}`))
      .data,
  start: async (payload: {
    jobPostingId?: string;
    interviewType: number;
    difficulty: number;
    questionCount: number;
  }): Promise<MockInterviewSession> =>
    (
      await apiClient.post<MockInterviewSession>(
        "/api/mock-interviews",
        payload,
      )
    ).data,
  submitAnswer: async (id: string, answerText: string) =>
    (await apiClient.post(`/api/mock-interviews/${id}/answer`, { answerText }))
      .data,
};
