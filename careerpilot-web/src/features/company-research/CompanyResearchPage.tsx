import { useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import { Alert, Box, Button, Card, CardContent, Chip, CircularProgress, MenuItem, Stack, TextField, Typography } from '@mui/material';
import { applicationsApi, companyResearchApi } from '../../api/careerpilotApi';
import { PageLoader } from '../../components/PageLoader';
import type { CompanyResearch } from '../../types/features';

export function CompanyResearchPage() {
  const [selectedAppId, setSelectedAppId] = useState('');
  const [research, setResearch] = useState<CompanyResearch | null>(null);
  const [sourceName, setSourceName] = useState('');
  const [sourceUrl, setSourceUrl] = useState('');
  const [summary, setSummary] = useState('');

  const appsQuery = useQuery({ queryKey: ['applications'], queryFn: applicationsApi.list });

  const loadMutation = useMutation({
    mutationFn: () => companyResearchApi.fromApplication(selectedAppId),
    onSuccess: (data) => setResearch(data),
  });

  const addSourceMutation = useMutation({
    mutationFn: () =>
      companyResearchApi.addSource(research!.companyId, {
        sourceName,
        sourceUrl: sourceUrl || undefined,
        sourceType: 1,
        confidenceLevel: 1,
        summary: summary || undefined,
        fetchFromUrl: false,
      }),
    onSuccess: async () => {
      setSourceName('');
      setSourceUrl('');
      setSummary('');
      setResearch(await companyResearchApi.synthesize(research!.companyId));
    },
  });

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Company Intelligence
          </Typography>
          {appsQuery.isLoading ? (
            <PageLoader category="Company Research" message="Loading tracked applications..." />
          ) : (
            <Box className="flex flex-wrap gap-2">
              <TextField select size="small" label="Select Tracked Application" value={selectedAppId} onChange={(e) => setSelectedAppId(e.target.value)} sx={{ minWidth: 300 }}>
                {appsQuery.data?.items.map((a) => (
                  <MenuItem key={a.id} value={a.id}>{a.companyName} — {a.jobTitle}</MenuItem>
                ))}
              </TextField>
              <Button
                variant="contained"
                className="cp-gradient-btn"
                disabled={!selectedAppId || loadMutation.isPending}
                onClick={() => loadMutation.mutate()}
                startIcon={loadMutation.isPending ? <CircularProgress size={16} color="inherit" /> : undefined}
              >
                {loadMutation.isPending ? 'Researching...' : 'Load & Synthesize'}
              </Button>
            </Box>
          )}
        </CardContent>
      </Card>

      {loadMutation.isPending && (
        <PageLoader category="Company Research — AI Synthesis" message="Synthesizing company overview, tech stack, and job requirements..." />
      )}
      {addSourceMutation.isPending && (
        <PageLoader category="Company Research — Source Attribution" message="Saving verified source and updating synthesis..." />
      )}
      {(loadMutation.isError || addSourceMutation.isError) && (
        <Alert severity="error">Failed to synthesize company research. Please verify fields and retry.</Alert>
      )}

      {research && (
        <Card variant="outlined">
          <CardContent>
            <Box className="flex items-center justify-between">
              <Typography variant="h6" sx={{ fontWeight: 700 }}>{research.companyName}</Typography>
              <Chip label={`Completeness: ${research.completenessPercent}%`} color="primary" />
            </Box>
            <Typography variant="body2" className="mt-2"><strong>Overview:</strong> {research.overview}</Typography>
            <Typography variant="body2" className="mt-1"><strong>Tech Stack:</strong> {research.engineeringTechStack}</Typography>
            <Typography variant="body2" className="mt-1"><strong>Job Requirements:</strong> {research.relevantJobRequirementsSummary}</Typography>

            <Box className="mt-4 flex flex-col gap-2 rounded border border-slate-200 p-3">
              <Typography variant="subtitle2" sx={{ fontWeight: 600 }}>Add Verified Source</Typography>
              <TextField size="small" label="Source Name (e.g., Official Engineering Blog)" value={sourceName} onChange={(e) => setSourceName(e.target.value)} />
              <TextField size="small" label="Source URL (optional)" value={sourceUrl} onChange={(e) => setSourceUrl(e.target.value)} />
              <TextField size="small" label="Summary" multiline minRows={2} value={summary} onChange={(e) => setSummary(e.target.value)} />
              <Button
                variant="outlined"
                disabled={!sourceName.trim() || !summary.trim() || addSourceMutation.isPending}
                onClick={() => addSourceMutation.mutate()}
                startIcon={addSourceMutation.isPending ? <CircularProgress size={16} /> : undefined}
              >
                {addSourceMutation.isPending ? 'Saving & Re-Synthesizing...' : 'Add Source & Re-Synthesize'}
              </Button>
            </Box>
          </CardContent>
        </Card>
      )}
    </Stack>
  );
}