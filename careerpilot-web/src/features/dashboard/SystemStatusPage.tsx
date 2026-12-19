import { useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  Container,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import RefreshIcon from '@mui/icons-material/Refresh';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import { healthApi } from '../../api/healthApi';

export function SystemStatusPage() {
  const [prompt, setPrompt] = useState(
    'Reply in one short sentence: CareerPilot AI frontend and Ollama are connected.'
  );

  const healthQuery = useQuery({
    queryKey: ['system-health'],
    queryFn: healthApi.getHealth,
    retry: 1,
  });

  const aiPingMutation = useMutation({
    mutationFn: healthApi.pingAI,
  });

  const handlePingSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    if (!prompt.trim()) return;
    aiPingMutation.mutate({ prompt: prompt.trim() });
  };

  return (
    <Container maxWidth="md" className="py-8">
      <Stack spacing={3}>
        <Box className="flex flex-wrap items-center justify-between gap-3">
          <Box>
            <Typography variant="h4" sx={{ fontWeight: 700 }}>
              CareerPilot AI — System Foundation
            </Typography>
            <Typography variant="body2" color="text.secondary">
              Week 1 verification for ASP.NET Core API, MySQL, and local Ollama inference
            </Typography>
          </Box>
          <Button
            variant="outlined"
            startIcon={<RefreshIcon />}
            onClick={() => healthQuery.refetch()}
            disabled={healthQuery.isFetching}
          >
            Refresh Status
          </Button>
        </Box>

        <Card variant="outlined">
          <CardContent>
            <Typography variant="h6" gutterBottom>
              Service Connectivity
            </Typography>

            {healthQuery.isLoading && (
              <Box className="flex items-center gap-3 py-4">
                <CircularProgress size={24} />
                <Typography variant="body2">Checking API, MySQL, and Ollama...</Typography>
              </Box>
            )}

            {healthQuery.isError && (
              <Alert severity="error">
                Unable to reach CareerPilot.API at{' '}
                {import.meta.env.VITE_API_BASE_URL || 'http://localhost:5080'}. Ensure the
                backend is running on the http profile.
              </Alert>
            )}

            {healthQuery.data && (
              <Stack spacing={2} className="mt-2">
                <Box className="flex flex-wrap gap-2">
                  <Chip
                    label={`API: ${healthQuery.data.status}`}
                    color={healthQuery.data.status === 'Healthy' ? 'success' : 'warning'}
                  />
                  <Chip
                    label={`MySQL: ${healthQuery.data.databaseStatus}`}
                    color={healthQuery.data.databaseStatus === 'Connected' ? 'success' : 'error'}
                  />
                  <Chip
                    label={`${healthQuery.data.aiProvider}: ${healthQuery.data.aiStatus}`}
                    color={healthQuery.data.aiStatus === 'Available' ? 'success' : 'warning'}
                  />
                </Box>
                <Typography variant="caption" color="text.secondary">
                  Environment: {healthQuery.data.environment} • Checked at:{' '}
                  {new Date(healthQuery.data.timestampUtc).toLocaleString()}
                </Typography>
              </Stack>
            )}
          </CardContent>
        </Card>

        <Card variant="outlined">
          <CardContent>
            <Typography variant="h6" gutterBottom>
              Local AI Inference Test (Qwen2.5 1.5B)
            </Typography>
            <Box component="form" onSubmit={handlePingSubmit} className="mt-3 flex flex-col gap-3">
              <TextField
                label="Short Prompt (max 500 chars)"
                value={prompt}
                onChange={(e) => setPrompt(e.target.value)}
                multiline
                minRows={2}
                slotProps={{ htmlInput: { maxLength: 500 } }}
                fullWidth
              />
              <Box>
                <Button
                  type="submit"
                  variant="contained"
                  startIcon={<AutoAwesomeIcon />}
                  disabled={aiPingMutation.isPending || !prompt.trim()}
                >
                  {aiPingMutation.isPending ? 'Generating...' : 'Test Local AI'}
                </Button>
              </Box>
            </Box>

            {aiPingMutation.isError && (
              <Alert severity="error" className="mt-4">
                Local AI request failed. Check that Ollama is running and qwen2.5:1.5b is pulled.
              </Alert>
            )}

            {aiPingMutation.data && (
              <Alert severity="success" className="mt-4">
                <Typography variant="subtitle2">
                  {aiPingMutation.data.provider} ({aiPingMutation.data.model})
                </Typography>
                <Typography variant="body2" className="mt-1">
                  {aiPingMutation.data.response}
                </Typography>
              </Alert>
            )}
          </CardContent>
        </Card>
      </Stack>
    </Container>
  );
}