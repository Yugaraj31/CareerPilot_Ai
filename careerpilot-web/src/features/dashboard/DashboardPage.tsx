import { useQuery } from '@tanstack/react-query';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  Grid,
  LinearProgress,
  Stack,
  Typography,
} from '@mui/material';
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { useNavigate } from 'react-router-dom';
import { dashboardApi } from '../../api/dashboardApi';
import { jobsApi } from '../../api/careerpilotApi';
import { PageLoader } from '../../components/PageLoader';
import { AiNeuralLogo } from '../../components/AiVisuals';

export function DashboardPage() {
  const navigate = useNavigate();
  const readinessQuery = useQuery({ queryKey: ['readiness'], queryFn: dashboardApi.getReadiness });
  const analyticsQuery = useQuery({ queryKey: ['analytics'], queryFn: dashboardApi.getAnalytics });
  const morningPicksQuery = useQuery({ queryKey: ['morning-picks'], queryFn: jobsApi.getMorningPicks });

  if (readinessQuery.isLoading || analyticsQuery.isLoading) {
    return (
      <PageLoader
        category="Dashboard & Analytics"
        message="Loading interview readiness metrics, application analytics, and morning job picks..."
      />
    );
  }

  if (readinessQuery.isError || analyticsQuery.isError) {
    return <Alert severity="error">Failed to load dashboard metrics from CareerPilot.API.</Alert>;
  }

  const readiness = readinessQuery.data!;
  const analytics = analyticsQuery.data!;

  const kpis = [
    { label: 'Jobs Discovered', value: analytics.totalJobsDiscovered },
    { label: 'Saved Jobs', value: analytics.savedJobsCount },
    { label: 'Submitted', value: analytics.applicationsSubmittedCount },
    { label: 'Shortlisted', value: analytics.shortlistedCount },
    { label: 'Interviews', value: analytics.interviewsScheduledCount },
    { label: 'Offers', value: analytics.offersCount },
    { label: 'Avg Match Score', value: analytics.averageJobMatchScore != null ? `${analytics.averageJobMatchScore}%` : '—' },
    { label: 'Study Progress', value: `${analytics.overallStudyProgressPercent}%` },
  ];

  return (
    <Stack spacing={3}>
      <Card
        variant="outlined"
        sx={{
          background: 'linear-gradient(135deg, #0b1120 0%, #1e1b4b 65%, #0f172a 100%)',
          color: '#ffffff',
          border: 'none',
        }}
      >
        <CardContent className="flex flex-wrap items-center justify-between gap-4 p-5">
          <Box className="flex items-center gap-3">
            <AiNeuralLogo size={44} />
            <Box>
              <Typography variant="h5" sx={{ fontWeight: 700, color: '#ffffff' }}>
                CareerPilot AI Command Center
              </Typography>
              <Typography variant="body2" sx={{ color: '#cbd5e1' }}>
                Track job compatibility, tailored applications, study sprints, and mock interview readiness in one workspace.
              </Typography>
            </Box>
          </Box>
          <Button variant="contained" className="cp-gradient-btn" onClick={() => navigate('/jobs')}>
            Explore Jobs & Match
          </Button>
        </CardContent>
      </Card>

      <Grid container spacing={2}>
        {kpis.map((kpi) => (
          <Grid key={kpi.label} size={{ xs: 6, sm: 3 }}>
            <Card variant="outlined">
              <CardContent>
                <Typography variant="caption" color="text.secondary">{kpi.label}</Typography>
                <Typography variant="h5" sx={{ fontWeight: 700 }}>{kpi.value}</Typography>
              </CardContent>
            </Card>
          </Grid>
        ))}
      </Grid>

      <Grid container spacing={3}>
        <Grid size={{ xs: 12, md: 5 }}>
          <Card variant="outlined" className="h-full">
            <CardContent>
              <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
                Interview Readiness: {readiness.overallReadinessScore}%
              </Typography>
              <Stack spacing={2} className="mt-3">
                <ProgressRow label="Technical Topics" value={readiness.technicalTopicCompletionPercent} />
                <ProgressRow label="Coding Exercises" value={readiness.codingExerciseCompletionPercent} />
                <ProgressRow label="Mock Interviews" value={readiness.averageMockInterviewScore ?? 0} />
                <ProgressRow label="Company Research" value={readiness.companyResearchCompletionPercent} />
              </Stack>

              {readiness.weakTopics.length > 0 && (
                <Box className="mt-4">
                  <Typography variant="subtitle2" gutterBottom>Weak Topics</Typography>
                  <Box className="flex flex-wrap gap-1.5">
                    {readiness.weakTopics.map((t) => (
                      <Chip key={t} label={t} color="warning" size="small" />
                    ))}
                  </Box>
                </Box>
              )}

              {readiness.recommendedNextActions.length > 0 && (
                <Box className="mt-4">
                  <Typography variant="subtitle2" gutterBottom>Recommended Next Actions</Typography>
                  <ul className="list-disc pl-5 text-sm text-slate-600">
                    {readiness.recommendedNextActions.map((a) => <li key={a}>{a}</li>)}
                  </ul>
                </Box>
              )}

              <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mt: 2 }}>
                {readiness.disclaimer}
              </Typography>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 7 }}>
          <Card variant="outlined" className="h-full">
            <CardContent>
              <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
                Weekly Preparation & Application Activity
              </Typography>
              <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mb: 1.5 }}>
                Applied → Shortlisted: {analytics.appliedToShortlistedRatePercent}% • Shortlisted → Interview: {analytics.shortlistedToInterviewRatePercent}%
              </Typography>
              <Box className="h-72 w-full">
                <ResponsiveContainer width="100%" height="100%">
                  <BarChart data={analytics.weeklyActivity}>
                    <CartesianGrid strokeDasharray="3 3" vertical={false} />
                    <XAxis dataKey="weekLabel" />
                    <YAxis allowDecimals={false} />
                    <Tooltip />
                    <Legend />
                    <Bar dataKey="applicationsSubmitted" name="Applications" fill="#4f46e5" radius={[4, 4, 0, 0]} />
                    <Bar dataKey="studyTopicsCompleted" name="Study Topics" fill="#059669" radius={[4, 4, 0, 0]} />
                    <Bar dataKey="mockInterviewsCompleted" name="Mock Interviews" fill="#0ea5e9" radius={[4, 4, 0, 0]} />
                  </BarChart>
                </ResponsiveContainer>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Card variant="outlined">
        <CardContent>
          <Box className="mb-3 flex items-center justify-between">
            <Typography variant="h6" sx={{ fontWeight: 700 }}>
              Profile-Matched Job Picks
            </Typography>
            <Button size="small" onClick={() => navigate('/jobs')}>Open Jobs & Match</Button>
          </Box>
          {morningPicksQuery.isLoading ? (
            <PageLoader category="Profile Job Matcher" message="Scoring recent jobs against your profile..." />
          ) : morningPicksQuery.data && morningPicksQuery.data.length > 0 ? (
            <Grid container spacing={2}>
              {morningPicksQuery.data.map((job) => (
                <Grid key={job.id} size={{ xs: 12, sm: 6, md: 4 }}>
                  <Card variant="outlined" sx={{ bgcolor: 'action.hover' }}>
                    <CardContent>
                      <Typography variant="subtitle2" sx={{ fontWeight: 700 }} noWrap>{job.title}</Typography>
                      <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mb: 1 }}>
                        {job.companyName} {job.location ? `• ${job.location}` : ''}
                      </Typography>
                      <Chip
                        label={`Match: ${job.latestMatchScore ?? 0}%`}
                        size="small"
                        color={(job.latestMatchScore ?? 0) >= 65 ? 'success' : 'primary'}
                      />
                    </CardContent>
                  </Card>
                </Grid>
              ))}
            </Grid>
          ) : (
            <Typography variant="body2" color="text.secondary">
              No jobs added yet. Go to Jobs & Match to paste a job description or sync a public board.
            </Typography>
          )}
        </CardContent>
      </Card>
    </Stack>
  );
}

function ProgressRow({ label, value }: { label: string; value: number }) {
  return (
    <Box>
      <Box className="mb-1 flex justify-between text-sm">
        <span>{label}</span>
        <span className="font-medium">{value}%</span>
      </Box>
      <LinearProgress variant="determinate" value={value} sx={{ height: 8, borderRadius: 4 }} />
    </Box>
  );
}