import { apiClient } from './client';
import type { AnalyticsDashboard, InterviewReadiness } from '../types/api';

export const dashboardApi = {
  getReadiness: async (): Promise<InterviewReadiness> => {
    const { data } = await apiClient.get<InterviewReadiness>('/api/Dashboard/readiness');
    return data;
  },

  getAnalytics: async (): Promise<AnalyticsDashboard> => {
    const { data } = await apiClient.get<AnalyticsDashboard>('/api/Dashboard/analytics');
    return data;
  },
};