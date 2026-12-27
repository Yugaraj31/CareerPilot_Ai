import { apiClient } from './client';
import type { CandidateExperience, CandidatePreferences, CandidateProfile, CandidateSkill } from '../types/api';

export const profileApi = {
  getProfile: async (): Promise<CandidateProfile> => {
    const { data } = await apiClient.get<CandidateProfile>('/api/Profile');
    return data;
  },

  updateProfile: async (payload: {
    fullName: string;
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
  }): Promise<CandidateProfile> => {
    const { data } = await apiClient.put<CandidateProfile>('/api/Profile', payload);
    return data;
  },

  addSkill: async (payload: { name: string; category?: string; proficiency: number; yearsOfExperience?: number }): Promise<CandidateSkill> => {
    const { data } = await apiClient.post<CandidateSkill>('/api/Profile/skills', payload);
    return data;
  },

  deleteSkill: async (id: string): Promise<void> => {
    await apiClient.delete(`/api/Profile/skills/${id}`);
  },

  addExperience: async (payload: {
    companyName: string;
    jobTitle: string;
    location?: string;
    startDate: string;
    endDate?: string | null;
    isCurrent: boolean;
    description?: string;
  }): Promise<CandidateExperience> => {
    const { data } = await apiClient.post<CandidateExperience>('/api/Profile/experiences', payload);
    return data;
  },

  deleteExperience: async (id: string): Promise<void> => {
    await apiClient.delete(`/api/Profile/experiences/${id}`);
  },
};