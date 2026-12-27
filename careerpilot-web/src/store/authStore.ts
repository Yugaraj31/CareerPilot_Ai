import { create } from 'zustand';
import type { AuthResponse, UserProfileSummary } from '../types/api';

const STORAGE_KEY = 'careerpilot_auth';

interface StoredAuth {
  accessToken: string;
  refreshToken: string;
  user: UserProfileSummary;
}

function loadInitialAuth(): Partial<StoredAuth> {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? (JSON.parse(raw) as StoredAuth) : {};
  } catch {
    return {};
  }
}

interface AuthState {
  accessToken: string | null;
  refreshToken: string | null;
  user: UserProfileSummary | null;
  setAuth: (data: AuthResponse) => void;
  clearAuth: () => void;
}

const initial = loadInitialAuth();

export const useAuthStore = create<AuthState>((set) => ({
  accessToken: initial.accessToken ?? null,
  refreshToken: initial.refreshToken ?? null,
  user: initial.user ?? null,

  setAuth: (data) => {
    const payload: StoredAuth = {
      accessToken: data.accessToken,
      refreshToken: data.refreshToken,
      user: data.user,
    };
    localStorage.setItem(STORAGE_KEY, JSON.stringify(payload));
    set(payload);
  },

  clearAuth: () => {
    localStorage.removeItem(STORAGE_KEY);
    set({ accessToken: null, refreshToken: null, user: null });
  },
}));