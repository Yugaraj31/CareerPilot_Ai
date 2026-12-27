import { useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import { Alert, Box, Button, Card, CardContent, Chip, MenuItem, Stack, TextField, Typography } from '@mui/material';
import { jobsApi, mockInterviewApi } from '../../api/careerpilotApi';
import type { InterviewEvaluation, MockInterviewSession } from '../../types/features';

export function MockInterviewPage() {
  const [jobId, setJobId] = useState('');
  const [interviewType, setInterviewType] = useState(5);
  const [difficulty, setDifficulty] = useState(2);
  const [session, setSession] = useState<MockInterviewSession | null>(null);
  const [answerText, setAnswerText] = useState('');
  const [lastEval, setLastEval] = useState<InterviewEvaluation | null>(null);

  const jobsQuery = useQuery({ queryKey: ['jobs', '', false], queryFn: () => jobsApi.list('', false) });

  const startMutation = useMutation({
    mutationFn: () =>
      mockInterviewApi.start({
        jobPostingId: jobId || undefined,
        interviewType,
        difficulty,
        questionCount: 4,
      }),
    onSuccess: (created) => {
      setSession(created);
      setLastEval(null);
      setAnswerText('');
    },
  });

  const submitMutation = useMutation({
    mutationFn: () => mockInterviewApi.submitAnswer(session!.id, answerText.trim()),
    onSuccess: (res) => {
      setLastEval(res.evaluation);
      setSession(res.session);
      setAnswerText('');
    },
  });

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Start Text-Based AI Mock Interview
          </Typography>
          <Box className="flex flex-wrap gap-2">
            <TextField select size="small" label="Target Job (optional)" value={jobId} onChange={(e) => setJobId(e.target.value)} sx={{ minWidth: 240 }}>
              <MenuItem value="">General .NET Full Stack</MenuItem>
              {jobsQuery.data?.items.map((j) => (
                <MenuItem key={j.id} value={j.id}>{j.companyName} — {j.title}</MenuItem>
              ))}
            </TextField>
            <TextField select size="small" label="Interview Type" value={interviewType} onChange={(e) => setInterviewType(Number(e.target.value))} sx={{ minWidth: 160 }}>
              <MenuItem value={1}>Technical</MenuItem>
              <MenuItem value={2}>System Design</MenuItem>
              <MenuItem value={3}>Behavioral</MenuItem>
              <MenuItem value={5}>Full-Stack Mixed</MenuItem>
            </TextField>
            <TextField select size="small" label="Difficulty" value={difficulty} onChange={(e) => setDifficulty(Number(e.target.value))} sx={{ minWidth: 140 }}>
              <MenuItem value={1}>Basic</MenuItem>
              <MenuItem value={2}>Intermediate</MenuItem>
              <MenuItem value={3}>Advanced</MenuItem>
            </TextField>
            <Button variant="contained" disabled={startMutation.isPending} onClick={() => startMutation.mutate()}>
              Start Session
            </Button>
          </Box>
        </CardContent>
      </Card>

      {lastEval && (
        <Alert severity="info">
          <Typography variant="subtitle2" sx={{ fontWeight: 700 }}>
            Last Answer Score: {lastEval.overallQuestionScore}/100
          </Typography>
          <Typography variant="body2" className="mt-1"><strong>Explanation:</strong> {lastEval.correctAnswerExplanation}</Typography>
          <Typography variant="body2" className="mt-1"><strong>Better Sample:</strong> {lastEval.betterSampleAnswer}</Typography>
          {lastEval.followUpQuestion && (
            <Typography variant="body2" className="mt-1"><strong>Follow-up to consider:</strong> {lastEval.followUpQuestion}</Typography>
          )}
        </Alert>
      )}

      {session?.currentQuestion && (
        <Card variant="outlined">
          <CardContent>
            <Chip label={`Question ${session.currentQuestionIndex + 1} of ${session.totalQuestions} • ${session.currentQuestion.topic}`} color="primary" size="small" />
            <Typography variant="h6" sx={{ fontWeight: 600, mt: 2 }}>
              {session.currentQuestion.questionText}
            </Typography>
            <TextField
              label="Your Answer (min 10 chars)"
              multiline
              minRows={4}
              fullWidth
              value={answerText}
              onChange={(e) => setAnswerText(e.target.value)}
              className="mt-4"
            />
            <Button
              variant="contained"
              className="mt-3"
              disabled={answerText.trim().length < 10 || submitMutation.isPending}
              onClick={() => submitMutation.mutate()}
            >
              {submitMutation.isPending ? 'Evaluating...' : 'Submit Answer'}
            </Button>
          </CardContent>
        </Card>
      )}

      {session && session.status === 2 && (
        <Alert severity="success">
          <Typography variant="h6" sx={{ fontWeight: 700 }}>
            Session Complete — Practice Score: {session.overallScore}/100
          </Typography>
          <Typography variant="body2" className="mt-1">{session.finalFeedbackSummary}</Typography>
          <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mt: 1 }}>
            {session.disclaimer}
          </Typography>
        </Alert>
      )}
    </Stack>
  );
}