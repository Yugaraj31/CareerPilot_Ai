import { apiClient } from './client';
import type { AIPingRequest, AIPingResponse, HealthResponse } from '../types/health';

export const healthApi = {
  getHealth: async (): Promise<HealthResponse> => {
    const { data } = await apiClient.get<HealthResponse>('/api/Health');
    return data;
  },

  pingAI: async (payload: AIPingRequest): Promise<AIPingResponse> => {
    const { data } = await apiClient.post<AIPingResponse>('/api/Health/ai-ping', payload);
    return data;
  },
};