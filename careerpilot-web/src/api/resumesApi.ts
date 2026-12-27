import { apiClient } from './client';
import type { ResumeAnalysis, ResumeDetail, ResumeSummary } from '../types/api';

export const resumesApi = {
  list: async (): Promise<ResumeSummary[]> => {
    const { data } = await apiClient.get<ResumeSummary[]>('/api/Resumes');
    return data;
  },

  getById: async (id: string): Promise<ResumeDetail> => {
    const { data } = await apiClient.get<ResumeDetail>(`/api/Resumes/${id}`);
    return data;
  },

  upload: async (file: File, title?: string, setAsPrimary = true): Promise<ResumeDetail> => {
    const formData = new FormData();
    formData.append('File', file);
    if (title) formData.append('Title', title);
    formData.append('SetAsPrimary', String(setAsPrimary));

    const { data } = await apiClient.post<ResumeDetail>('/api/Resumes/upload', formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    });
    return data;
  },

  analyze: async (id: string): Promise<ResumeAnalysis> => {
    const { data } = await apiClient.post<ResumeAnalysis>(`/api/Resumes/${id}/analyze`);
    return data;
  },

  remove: async (id: string): Promise<void> => {
    await apiClient.delete(`/api/Resumes/${id}`);
  },
};