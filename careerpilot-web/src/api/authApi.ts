import { apiClient } from './client';
import type { AuthResponse, UserProfileSummary } from '../types/api';

export const authApi = {
  login: async (payload: { usernameOrEmail: string; password: string }): Promise<AuthResponse> => {
    const { data } = await apiClient.post<AuthResponse>('/api/Auth/login', payload);
    return data;
  },

  register: async (payload: { fullName: string; userName?: string; email: string; password: string }): Promise<AuthResponse> => {
    const { data } = await apiClient.post<AuthResponse>('/api/Auth/register', payload);
    return data;
  },

  logout: async (refreshToken: string | null): Promise<void> => {
    if (!refreshToken) return;
    await apiClient.post('/api/Auth/logout', { refreshToken });
  },

  me: async (): Promise<UserProfileSummary> => {
    const { data } = await apiClient.get<UserProfileSummary>('/api/Auth/me');
    return data;
  },
};