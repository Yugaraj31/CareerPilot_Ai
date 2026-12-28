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
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import RefreshIcon from '@mui/icons-material/Refresh';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import { healthApi } from '../../api/healthApi';
import { PageLoader } from '../../components/PageLoader';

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
    <Stack spacing={3}>
      <Box className="flex flex-wrap items-center justify-between gap-3">
        <Box>
          <Typography variant="h5" sx={{ fontWeight: 700 }}>
            System & Local AI Diagnostics
          </Typography>
          <Typography variant="body2" color="text.secondary">
            Live status for ASP.NET Core API, MySQL 8.x, and local Ollama inference
          </Typography>
        </Box>
        <Button
          variant="outlined"
          startIcon={healthQuery.isFetching ? <CircularProgress size={16} /> : <RefreshIcon />}
          onClick={() => healthQuery.refetch()}
          disabled={healthQuery.isFetching}
        >
          {healthQuery.isFetching ? 'Refreshing...' : 'Refresh Status'}
        </Button>
      </Box>

      {healthQuery.isLoading && (
        <PageLoader category="System Status" message="Checking API, MySQL, and Ollama..." />
      )}

      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Service Connectivity
          </Typography>

          {healthQuery.isError && (
            <Alert severity="error">
              Unable to reach CareerPilot.API. Ensure the backend is running on the http profile.
            </Alert>
          )}

          {healthQuery.data && (
            <Stack spacing={2} className="mt-2">
              <Box className="flex flex-wrap gap-2">
                <Chip label={`API: ${healthQuery.data.status}`} color={healthQuery.data.status === 'Healthy' ? 'success' : 'warning'} />
                <Chip label={`MySQL: ${healthQuery.data.databaseStatus}`} color={healthQuery.data.databaseStatus === 'Connected' ? 'success' : 'error'} />
                <Chip label={`${healthQuery.data.aiProvider}: ${healthQuery.data.aiStatus}`} color={healthQuery.data.aiStatus === 'Available' ? 'success' : 'warning'} />
              </Box>
              <Typography variant="caption" color="text.secondary">
                Environment: {healthQuery.data.environment} • Checked at: {new Date(healthQuery.data.timestampUtc).toLocaleString()}
              </Typography>
            </Stack>
          )}
        </CardContent>
      </Card>

      {aiPingMutation.isPending && (
        <PageLoader category="System Status — Local AI" message="Waiting for Ollama (qwen2.5:1.5b) CPU response..." />
      )}

      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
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
                className="cp-gradient-btn"
                startIcon={aiPingMutation.isPending ? <CircularProgress size={16} color="inherit" /> : <AutoAwesomeIcon />}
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
              <Typography variant="subtitle2" sx={{ fontWeight: 700 }}>
                {aiPingMutation.data.provider} ({aiPingMutation.data.model})
              </Typography>
              <Typography variant="body2" className="mt-1">{aiPingMutation.data.response}</Typography>
            </Alert>
          )}
        </CardContent>
      </Card>
    </Stack>
  );
}