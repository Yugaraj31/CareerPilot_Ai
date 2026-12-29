import { create } from 'zustand';

export type ThemeMode = 'dark' | 'light';

const THEME_KEY = 'careerpilot_theme';

function loadInitialTheme(): ThemeMode {
  try {
    const saved = localStorage.getItem(THEME_KEY);
    const mode: ThemeMode = saved === 'light' ? 'light' : 'dark';
    document.documentElement.setAttribute('data-theme', mode);
    return mode;
  } catch {
    document.documentElement.setAttribute('data-theme', 'dark');
    return 'dark';
  }
}

interface ThemeState {
  mode: ThemeMode;
  toggleMode: () => void;
}

export const useThemeStore = create<ThemeState>((set, get) => ({
  mode: loadInitialTheme(),
  toggleMode: () => {
    const next: ThemeMode = get().mode === 'dark' ? 'light' : 'dark';
    localStorage.setItem(THEME_KEY, next);
    document.documentElement.setAttribute('data-theme', next);
    set({ mode: next });
  },
}));