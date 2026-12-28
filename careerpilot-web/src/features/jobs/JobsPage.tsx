import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  Grid,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import BookmarkIcon from '@mui/icons-material/Bookmark';
import BookmarkBorderIcon from '@mui/icons-material/BookmarkBorder';
import { jobsApi } from '../../api/careerpilotApi';
import { resumesApi } from '../../api/resumesApi';
import { PageLoader } from '../../components/PageLoader';
import type { ResumeVersionDetail } from '../../types/features';

export function JobsPage() {
  const queryClient = useQueryClient();
  const [search, setSearch] = useState('');
  const [savedOnly, setSavedOnly] = useState(false);
  const [selectedJobId, setSelectedJobId] = useState<string | null>(null);
  const [tailoredVersion, setTailoredVersion] = useState<ResumeVersionDetail | null>(null);

  const [companyName, setCompanyName] = useState('');
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [boardName, setBoardName] = useState('');
  const [providerKey, setProviderKey] = useState('Lever');
  const [boardToken, setBoardToken] = useState('');

  const jobsQuery = useQuery({
    queryKey: ['jobs', search, savedOnly],
    queryFn: () => jobsApi.list(search, savedOnly),
  });
  const detailQuery = useQuery({
    queryKey: ['job', selectedJobId],
    queryFn: () => jobsApi.getById(selectedJobId!),
    enabled: !!selectedJobId,
  });
  const resumesQuery = useQuery({ queryKey: ['resumes'], queryFn: resumesApi.list });
  const sourcesQuery = useQuery({ queryKey: ['job-sources'], queryFn: jobsApi.listSources });

  const createJobMutation = useMutation({
    mutationFn: () =>
      jobsApi.create({ companyName, title, description, remoteType: 2, employmentType: 1 }),
    onSuccess: (created) => {
      setCompanyName('');
      setTitle('');
      setDescription('');
      setSelectedJobId(created.id);
      queryClient.invalidateQueries({ queryKey: ['jobs'] });
    },
  });

  const matchMutation = useMutation({
    mutationFn: (id: string) => jobsApi.calculateMatch(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['jobs'] });
      queryClient.invalidateQueries({ queryKey: ['job', selectedJobId] });
    },
  });

  const saveMutation = useMutation({
    mutationFn: ({ id, isSaved }: { id: string; isSaved: boolean }) => jobsApi.toggleSave(id, isSaved),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['jobs'] });
      queryClient.invalidateQueries({ queryKey: ['job', selectedJobId] });
    },
  });

  const tailorMutation = useMutation({
    mutationFn: ({ resumeId, jobId }: { resumeId: string; jobId: string }) => jobsApi.tailorResume(resumeId, jobId),
    onSuccess: (version) => setTailoredVersion(version),
  });

  const addSourceMutation = useMutation({
    mutationFn: () => jobsApi.createSource({ name: boardName, providerKey, boardTokenOrFeedUrl: boardToken }),
    onSuccess: async (src) => {
      setBoardName('');
      setBoardToken('');
      await jobsApi.syncSource(src.id);
      queryClient.invalidateQueries({ queryKey: ['job-sources'] });
      queryClient.invalidateQueries({ queryKey: ['jobs'] });
    },
  });

  const syncMutation = useMutation({
    mutationFn: jobsApi.syncSource,
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['job-sources'] });
      queryClient.invalidateQueries({ queryKey: ['jobs'] });
    },
  });

  const primaryResume = resumesQuery.data?.find((r) => r.isPrimary) ?? resumesQuery.data?.[0];

  return (
    <Stack spacing={3}>
      <Grid container spacing={3}>
        <Grid size={{ xs: 12, md: 6 }}>
          <Card variant="outlined">
            <CardContent>
              <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
                Paste Job Description
              </Typography>
              <Stack spacing={2} className="mt-2">
                <TextField size="small" label="Company Name" value={companyName} onChange={(e) => setCompanyName(e.target.value)} />
                <TextField size="small" label="Job Title" value={title} onChange={(e) => setTitle(e.target.value)} />
                <TextField size="small" label="Job Description (min 30 chars)" multiline minRows={3} value={description} onChange={(e) => setDescription(e.target.value)} />
                <Button
                  variant="contained"
                  className="cp-gradient-btn"
                  disabled={!companyName.trim() || !title.trim() || description.trim().length < 30 || createJobMutation.isPending}
                  onClick={() => createJobMutation.mutate()}
                  startIcon={createJobMutation.isPending ? <CircularProgress size={16} color="inherit" /> : undefined}
                >
                  {createJobMutation.isPending ? 'Extracting Requirements...' : 'Add Job & Extract Requirements'}
                </Button>
              </Stack>
            </CardContent>
          </Card>
        </Grid>

        <Grid size={{ xs: 12, md: 6 }}>
          <Card variant="outlined">
            <CardContent>
              <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
                Public Job Discovery (Greenhouse / Lever / RSS)
              </Typography>
              <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mb: 1.5 }}>
                Connect official public career feeds (e.g. Lever handle &quot;leverdemo&quot;) to sync open jobs automatically.
              </Typography>
              <Stack spacing={2}>
                <TextField size="small" label="Company / Board Name" value={boardName} onChange={(e) => setBoardName(e.target.value)} />
                <Box className="flex gap-2">
                  <TextField select size="small" label="Provider" value={providerKey} onChange={(e) => setProviderKey(e.target.value)} sx={{ minWidth: 140 }}>
                    <MenuItem value="Greenhouse">Greenhouse</MenuItem>
                    <MenuItem value="Lever">Lever</MenuItem>
                    <MenuItem value="Rss">RSS Feed</MenuItem>
                  </TextField>
                  <TextField size="small" label="Board Token or Feed URL" fullWidth value={boardToken} onChange={(e) => setBoardToken(e.target.value)} />
                </Box>
                <Button
                  variant="outlined"
                  disabled={!boardName.trim() || !boardToken.trim() || addSourceMutation.isPending}
                  onClick={() => addSourceMutation.mutate()}
                  startIcon={addSourceMutation.isPending ? <CircularProgress size={16} /> : undefined}
                >
                  {addSourceMutation.isPending ? 'Syncing Public Board...' : 'Add Source & Sync Jobs'}
                </Button>
                {sourcesQuery.data && sourcesQuery.data.length > 0 && (
                  <Box className="flex flex-wrap gap-1.5">
                    {sourcesQuery.data.map((s) => (
                      <Chip key={s.id} label={`Sync ${s.name}`} size="small" onClick={() => syncMutation.mutate(s.id)} />
                    ))}
                  </Box>
                )}
              </Stack>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {createJobMutation.isPending && (
        <PageLoader category="Jobs & Match — Requirement Extractor" message="Parsing skills, experience, frameworks, and databases from JD..." />
      )}
      {(addSourceMutation.isPending || syncMutation.isPending) && (
        <PageLoader category="Jobs & Match — Public Job Discovery" message="Fetching open roles and checking for duplicates..." />
      )}
      {matchMutation.isPending && (
        <PageLoader category="Jobs & Match — Compatibility Scorer" message="Comparing job requirements against your profile and resume..." />
      )}
      {tailorMutation.isPending && (
        <PageLoader category="Jobs & Match — Resume Tailoring" message="Generating tailored resume version and cover letter..." />
      )}
      {(createJobMutation.isError || addSourceMutation.isError || matchMutation.isError || tailorMutation.isError) && (
        <Alert severity="error">An action failed. Verify inputs or public board token and try again.</Alert>
      )}

      <Card variant="outlined">
        <CardContent>
          <Box className="mb-3 flex flex-wrap items-center gap-2">
            <TextField size="small" label="Search jobs or skills" value={search} onChange={(e) => setSearch(e.target.value)} />
            <Button variant={savedOnly ? 'contained' : 'outlined'} onClick={() => setSavedOnly(!savedOnly)}>
              {savedOnly ? 'Showing Saved Only' : 'Filter Saved'}
            </Button>
          </Box>
          {jobsQuery.isLoading ? (
            <PageLoader category="Jobs & Match" message="Loading discovered jobs..." />
          ) : (
            <Stack spacing={1.5}>
              {jobsQuery.data?.items.map((job) => (
                <Box key={job.id} className="flex flex-wrap items-center justify-between gap-2 rounded border border-slate-200 p-3">
                  <Box>
                    <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>{job.title}</Typography>
                    <Typography variant="caption" color="text.secondary">
                      {job.companyName} {job.location ? `• ${job.location}` : ''} {job.latestMatchScore != null ? `• Match: ${job.latestMatchScore}%` : ''}
                    </Typography>
                  </Box>
                  <Box className="flex gap-2">
                    <Button
                      size="small"
                      startIcon={job.isSaved ? <BookmarkIcon /> : <BookmarkBorderIcon />}
                      onClick={() => saveMutation.mutate({ id: job.id, isSaved: job.isSaved })}
                    >
                      {job.isSaved ? 'Saved' : 'Save'}
                    </Button>
                    <Button size="small" variant="outlined" onClick={() => { setSelectedJobId(job.id); setTailoredVersion(null); }}>
                      Inspect & Match
                    </Button>
                  </Box>
                </Box>
              ))}
            </Stack>
          )}
        </CardContent>
      </Card>

      {detailQuery.isFetching && (
        <PageLoader category="Jobs & Match" message="Loading job details and compatibility breakdown..." />
      )}

      {detailQuery.data && (
        <Card variant="outlined">
          <CardContent>
            <Box className="flex flex-wrap items-center justify-between gap-2">
              <Typography variant="h6" sx={{ fontWeight: 700 }}>
                {detailQuery.data.title} — {detailQuery.data.companyName}
              </Typography>
              <Box className="flex gap-2">
                <Button
                  variant="contained"
                  className="cp-gradient-btn"
                  onClick={() => matchMutation.mutate(detailQuery.data.id)}
                  disabled={matchMutation.isPending}
                  startIcon={matchMutation.isPending ? <CircularProgress size={16} color="inherit" /> : undefined}
                >
                  {matchMutation.isPending ? 'Scoring...' : 'Calculate Match Score'}
                </Button>
                {primaryResume && (
                  <Button
                    variant="outlined"
                    onClick={() => tailorMutation.mutate({ resumeId: primaryResume.id, jobId: detailQuery.data.id })}
                    disabled={tailorMutation.isPending}
                    startIcon={tailorMutation.isPending ? <CircularProgress size={16} /> : undefined}
                  >
                    {tailorMutation.isPending ? 'Tailoring...' : 'Tailor Resume & Cover Letter'}
                  </Button>
                )}
              </Box>
            </Box>

            {detailQuery.data.latestMatch && (
              <Box className="mt-4 rounded bg-slate-50 p-4">
                <Typography variant="h6" sx={{ fontWeight: 700 }}>
                  Compatibility Score: {detailQuery.data.latestMatch.overallScore}/100
                </Typography>
                <Box className="mt-2 flex flex-wrap gap-1.5">
                  {detailQuery.data.latestMatch.matchingSkills.map((s) => <Chip key={s} label={`✓ ${s}`} color="success" size="small" />)}
                  {detailQuery.data.latestMatch.partiallyMatchingSkills.map((s) => <Chip key={s} label={`~ ${s}`} color="info" size="small" />)}
                  {detailQuery.data.latestMatch.missingSkills.map((s) => <Chip key={s} label={`✕ ${s}`} color="warning" size="small" />)}
                </Box>
                <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mt: 1.5 }}>
                  {detailQuery.data.latestMatch.disclaimer}
                </Typography>
              </Box>
            )}

            {tailoredVersion && primaryResume && (
              <Alert severity="success" className="mt-4">
                <Typography variant="subtitle2" sx={{ fontWeight: 700 }}>
                  Tailored Version #{tailoredVersion.versionNumber}: {tailoredVersion.versionLabel}
                </Typography>
                <Typography variant="body2" className="mt-1">{tailoredVersion.changesExplanation}</Typography>
                <Box className="mt-2 flex gap-2">
                  <Button size="small" variant="contained" onClick={() => jobsApi.downloadExport(primaryResume.id, tailoredVersion.id, 'pdf', 'tailored-resume')}>
                    Download PDF
                  </Button>
                  <Button size="small" variant="outlined" onClick={() => jobsApi.downloadExport(primaryResume.id, tailoredVersion.id, 'docx', 'tailored-resume')}>
                    Download DOCX
                  </Button>
                </Box>
              </Alert>
            )}
          </CardContent>
        </Card>
      )}
    </Stack>
  );
}