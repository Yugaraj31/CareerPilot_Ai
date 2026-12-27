import { useQuery } from '@tanstack/react-query';
import {
  Alert,
  Box,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  Grid,
  LinearProgress,
  Stack,
  Typography,
} from '@mui/material';
import { Bar, BarChart, CartesianGrid, Legend, ResponsiveContainer, Tooltip, XAxis, YAxis } from 'recharts';
import { dashboardApi } from '../../api/dashboardApi';

export function DashboardPage() {
  const readinessQuery = useQuery({ queryKey: ['readiness'], queryFn: dashboardApi.getReadiness });
  const analyticsQuery = useQuery({ queryKey: ['analytics'], queryFn: dashboardApi.getAnalytics });

  if (readinessQuery.isLoading || analyticsQuery.isLoading) {
    return (
      <Box className="flex items-center justify-center py-12">
        <CircularProgress />
      </Box>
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
                    <Bar dataKey="applicationsSubmitted" name="Applications" fill="#1d4ed8" radius={[4, 4, 0, 0]} />
                    <Bar dataKey="studyTopicsCompleted" name="Study Topics" fill="#059669" radius={[4, 4, 0, 0]} />
                    <Bar dataKey="mockInterviewsCompleted" name="Mock Interviews" fill="#d97706" radius={[4, 4, 0, 0]} />
                  </BarChart>
                </ResponsiveContainer>
              </Box>
            </CardContent>
          </Card>
        </Grid>
      </Grid>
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