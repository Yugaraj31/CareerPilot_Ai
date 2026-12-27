import { Route, Routes } from 'react-router-dom';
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
  return (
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
  );
}

export default App;