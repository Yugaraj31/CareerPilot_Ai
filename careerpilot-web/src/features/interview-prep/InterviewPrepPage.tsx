import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { Box, Button, Card, CardContent, Checkbox, Chip, MenuItem, Stack, TextField, Typography } from '@mui/material';
import { interviewPrepApi, jobsApi } from '../../api/careerpilotApi';

const SOURCE_LABELS: Record<number, string> = {
  1: 'AI Practice',
  2: 'Curated Practice',
  3: 'Community Reported',
  4: 'Candidate Experience',
};

export function InterviewPrepPage() {
  const queryClient = useQueryClient();
  const [jobId, setJobId] = useState('');
  const [topicFilter, setTopicFilter] = useState('');

  const jobsQuery = useQuery({ queryKey: ['jobs', '', false], queryFn: () => jobsApi.list('', false) });
  const questionsQuery = useQuery({
    queryKey: ['interview-questions', topicFilter],
    queryFn: () => interviewPrepApi.list(topicFilter),
  });

  const generateMutation = useMutation({
    mutationFn: () => interviewPrepApi.generate(jobId),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['interview-questions'] }),
  });

  const practiceMutation = useMutation({
    mutationFn: ({ id, isPracticed }: { id: string; isPracticed: boolean }) =>
      interviewPrepApi.togglePracticed(id, isPracticed),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['interview-questions'] }),
  });

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Generate Role-Relevant Interview Questions
          </Typography>
          <Box className="flex flex-wrap gap-2">
            <TextField select size="small" label="Target Job" value={jobId} onChange={(e) => setJobId(e.target.value)} sx={{ minWidth: 280 }}>
              {jobsQuery.data?.items.map((j) => (
                <MenuItem key={j.id} value={j.id}>{j.companyName} — {j.title}</MenuItem>
              ))}
            </TextField>
            <Button variant="contained" disabled={!jobId || generateMutation.isPending} onClick={() => generateMutation.mutate()}>
              {generateMutation.isPending ? 'Generating...' : 'Generate Questions'}
            </Button>
            <TextField size="small" label="Filter by topic" value={topicFilter} onChange={(e) => setTopicFilter(e.target.value)} />
          </Box>
        </CardContent>
      </Card>

      <Stack spacing={2}>
        {questionsQuery.data?.items.map((q) => (
          <Card key={q.id} variant="outlined">
            <CardContent>
              <Box className="flex items-start justify-between gap-2">
                <Box>
                  <Box className="mb-1 flex flex-wrap gap-1.5">
                    <Chip label={q.topic} size="small" color="primary" />
                    <Chip label={SOURCE_LABELS[q.sourceClassification] ?? 'Practice'} size="small" variant="outlined" />
                  </Box>
                  <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>{q.questionText}</Typography>
                </Box>
                <Checkbox
                  checked={q.isPracticed}
                  onChange={(e) => practiceMutation.mutate({ id: q.id, isPracticed: e.target.checked })}
                />
              </Box>
              <Typography variant="body2" className="mt-2"><strong>Expected Answer:</strong> {q.expectedAnswer}</Typography>
              <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mt: 1 }}>
                {q.explanation}
              </Typography>
            </CardContent>
          </Card>
        ))}
      </Stack>
    </Stack>
  );
}