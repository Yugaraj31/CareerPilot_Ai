import { useMemo } from 'react';
import { CssBaseline, ThemeProvider, createTheme } from '@mui/material';
import { Route, Routes } from 'react-router-dom';
import { useThemeStore } from './store/themeStore';
import { AppLayout } from './layouts/AppLayout';
import { ProtectedRoute } from './routes/ProtectedRoute';
import { LoginPage } from './features/auth/LoginPage';
import { RegisterPage } from './features/auth/RegisterPage';
import { DashboardPage } from './features/dashboard/DashboardPage';
import { ProfilePage } from './features/profile/ProfilePage';
import { ResumesPage } from './features/resume/ResumesPage';
import { JobsPage } from './features/jobs/JobsPage';
import { ApplicationsPage } from './features/applications/ApplicationsPage';
import { CompanyResearchPage } from './features/company-research/CompanyResearchPage';
import { InterviewPrepPage } from './features/interview-prep/InterviewPrepPage';
import { StudyPlannerPage } from './features/study-planner/StudyPlannerPage';
import { MockInterviewPage } from './features/mock-interview/MockInterviewPage';
import { SystemStatusPage } from './features/dashboard/SystemStatusPage';

export function App() {
  const mode = useThemeStore((s) => s.mode);

  const theme = useMemo(
    () =>
      createTheme({
        palette: {
          mode,
          primary: { main: mode === 'dark' ? '#818cf8' : '#4f46e5' },
          secondary: { main: '#06b6d4' },
          background:
            mode === 'dark'
              ? { default: '#050816', paper: '#0d1326' }
              : { default: '#f4f6fb', paper: '#ffffff' },
          divider: mode === 'dark' ? 'rgba(148, 163, 184, 0.16)' : '#e2e8f0',
        },
        shape: { borderRadius: 12 },
        components: {
          MuiCard: {
            styleOverrides: {
              root: {
                backgroundImage: 'none',
                borderColor: mode === 'dark' ? 'rgba(148, 163, 184, 0.18)' : '#e2e8f0',
                boxShadow:
                  mode === 'dark'
                    ? '0 8px 30px rgba(2, 6, 23, 0.45)'
                    : '0 2px 12px rgba(15, 23, 42, 0.05)',
              },
            },
          },
          MuiButton: {
            styleOverrides: {
              root: { textTransform: 'none', fontWeight: 600 },
            },
          },
        },
      }),
    [mode]
  );

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Routes>
        <Route path="/login" element={<LoginPage />} />
        <Route path="/register" element={<RegisterPage />} />

        <Route element={<ProtectedRoute />}>
          <Route element={<AppLayout />}>
            <Route path="/" element={<DashboardPage />} />
            <Route path="/profile" element={<ProfilePage />} />
            <Route path="/resumes" element={<ResumesPage />} />
            <Route path="/jobs" element={<JobsPage />} />
            <Route path="/applications" element={<ApplicationsPage />} />
            <Route path="/company-research" element={<CompanyResearchPage />} />
            <Route path="/interview-prep" element={<InterviewPrepPage />} />
            <Route path="/study-planner" element={<StudyPlannerPage />} />
            <Route path="/mock-interview" element={<MockInterviewPage />} />
            <Route path="/system-status" element={<SystemStatusPage />} />
          </Route>
        </Route>
      </Routes>
    </ThemeProvider>
  );
}

export default App;