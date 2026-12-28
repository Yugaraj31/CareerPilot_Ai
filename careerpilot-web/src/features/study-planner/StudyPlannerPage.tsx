import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Checkbox,
  Chip,
  CircularProgress,
  LinearProgress,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import { jobsApi, studyPlannerApi } from '../../api/careerpilotApi';
import { PageLoader } from '../../components/PageLoader';

export function StudyPlannerPage() {
  const queryClient = useQueryClient();
  const [jobId, setJobId] = useState('');
  const [mode, setMode] = useState(2);
  const [hours, setHours] = useState('2');
  const [selectedPlanId, setSelectedPlanId] = useState<string | null>(null);

  const jobsQuery = useQuery({ queryKey: ['jobs', '', false], queryFn: () => jobsApi.list('', false) });
  const plansQuery = useQuery({ queryKey: ['study-plans'], queryFn: studyPlannerApi.list });
  const planDetailQuery = useQuery({
    queryKey: ['study-plan', selectedPlanId],
    queryFn: () => studyPlannerApi.getById(selectedPlanId!),
    enabled: !!selectedPlanId,
  });

  const generateMutation = useMutation({
    mutationFn: () =>
      studyPlannerApi.generate({
        jobPostingId: jobId || undefined,
        mode,
        dailyStudyHours: Number(hours) || 2,
      }),
    onSuccess: (created) => {
      setSelectedPlanId(created.id);
      queryClient.invalidateQueries({ queryKey: ['study-plans'] });
    },
  });

  const topicMutation = useMutation({
    mutationFn: ({ topicId, isCompleted, isWeak }: { topicId: string; isCompleted: boolean; isWeak: boolean }) =>
      studyPlannerApi.updateTopic(selectedPlanId!, topicId, isCompleted, isWeak),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['study-plan', selectedPlanId] });
      queryClient.invalidateQueries({ queryKey: ['study-plans'] });
    },
  });

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Generate Study Plan
          </Typography>
          <Box className="flex flex-wrap gap-2">
            <TextField select size="small" label="Target Job (optional)" value={jobId} onChange={(e) => setJobId(e.target.value)} sx={{ minWidth: 240 }}>
              <MenuItem value="">General .NET Full Stack</MenuItem>
              {jobsQuery.data?.items.map((j) => (
                <MenuItem key={j.id} value={j.id}>{j.companyName} — {j.title}</MenuItem>
              ))}
            </TextField>
            <TextField select size="small" label="Study Mode" value={mode} onChange={(e) => setMode(Number(e.target.value))} sx={{ minWidth: 180 }}>
              <MenuItem value={1}>Quick (1–2 days)</MenuItem>
              <MenuItem value={2}>Standard (5–7 days)</MenuItem>
              <MenuItem value={3}>Deep (2–4 weeks)</MenuItem>
            </TextField>
            <TextField size="small" label="Hours/Day" type="number" value={hours} onChange={(e) => setHours(e.target.value)} sx={{ width: 110 }} />
            <Button
              variant="contained"
              className="cp-gradient-btn"
              disabled={generateMutation.isPending}
              onClick={() => generateMutation.mutate()}
              startIcon={generateMutation.isPending ? <CircularProgress size={16} color="inherit" /> : undefined}
            >
              {generateMutation.isPending ? 'Building Plan...' : 'Create Plan'}
            </Button>
          </Box>
          {generateMutation.isError && <Alert severity="error" className="mt-3">Failed to create study plan.</Alert>}
        </CardContent>
      </Card>

      {generateMutation.isPending && (
        <PageLoader category="Study Planner — Schedule Builder" message="Building daily study targets, weak-topic priorities, flashcards, and coding exercises..." />
      )}

      {plansQuery.isLoading ? (
        <PageLoader category="Study Planner" message="Loading your study plans..." />
      ) : plansQuery.isError ? (
        <Alert severity="error">Failed to load study plans.</Alert>
      ) : (
        <Box className="flex flex-wrap gap-2">
          {plansQuery.data?.map((p) => (
            <Chip
              key={p.id}
              label={`${p.title} (${p.completionPercent}%)`}
              color={selectedPlanId === p.id ? 'primary' : 'default'}
              onClick={() => setSelectedPlanId(p.id)}
            />
          ))}
        </Box>
      )}

      {planDetailQuery.isFetching && (
        <PageLoader category="Study Planner" message="Loading daily lessons and progress..." />
      )}

      {planDetailQuery.data && (
        <Stack spacing={2}>
          <Card variant="outlined">
            <CardContent>
              <Typography variant="h6" sx={{ fontWeight: 700 }}>
                {planDetailQuery.data.title} — {planDetailQuery.data.completionPercent}% Complete
              </Typography>
              <LinearProgress variant="determinate" value={planDetailQuery.data.completionPercent} sx={{ mt: 1, height: 8, borderRadius: 4 }} />
            </CardContent>
          </Card>

          {planDetailQuery.data.days.map((day) => (
            <Card key={day.id} variant="outlined">
              <CardContent>
                <Typography variant="subtitle1" sx={{ fontWeight: 700 }}>
                  Day {day.dayNumber}: {day.title} ({day.scheduledDate})
                </Typography>
                <Stack spacing={1} className="mt-2">
                  {day.topics.map((t) => (
                    <Box key={t.id} className="flex items-start justify-between rounded border border-slate-200 p-2">
                      <Box>
                        <Typography variant="body2" sx={{ fontWeight: 600 }}>
                          {t.topicName} {t.isWeakTopic && <Chip label="Weak Topic" size="small" color="warning" sx={{ ml: 1 }} />}
                        </Typography>
                        <Typography variant="caption" color="text.secondary">{t.lessonSummary}</Typography>
                      </Box>
                      <Checkbox
                        checked={t.isCompleted}
                        disabled={topicMutation.isPending}
                        onChange={(e) => topicMutation.mutate({ topicId: t.id, isCompleted: e.target.checked, isWeak: t.isWeakTopic })}
                      />
                    </Box>
                  ))}
                </Stack>
              </CardContent>
            </Card>
          ))}
        </Stack>
      )}
    </Stack>
  );
}