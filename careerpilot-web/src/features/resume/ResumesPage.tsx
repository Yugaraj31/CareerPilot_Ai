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
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import UploadFileIcon from '@mui/icons-material/UploadFile';
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome';
import { resumesApi } from '../../api/resumesApi';
import { PageLoader } from '../../components/PageLoader';

export function ResumesPage() {
  const queryClient = useQueryClient();
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const [title, setTitle] = useState('');
  const [file, setFile] = useState<File | null>(null);

  const listQuery = useQuery({ queryKey: ['resumes'], queryFn: resumesApi.list });
  const detailQuery = useQuery({
    queryKey: ['resume', selectedId],
    queryFn: () => resumesApi.getById(selectedId!),
    enabled: !!selectedId,
  });

  const uploadMutation = useMutation({
    mutationFn: () => resumesApi.upload(file!, title || undefined, true),
    onSuccess: (created) => {
      setFile(null);
      setTitle('');
      setSelectedId(created.id);
      queryClient.invalidateQueries({ queryKey: ['resumes'] });
    },
  });

  const analyzeMutation = useMutation({
    mutationFn: (id: string) => resumesApi.analyze(id),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['resumes'] });
      queryClient.invalidateQueries({ queryKey: ['resume', selectedId] });
    },
  });

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Upload Resume (PDF or DOCX, max 5 MB)
          </Typography>
          <Box className="mt-2 flex flex-wrap items-center gap-3">
            <TextField size="small" label="Resume Title (optional)" value={title} onChange={(e) => setTitle(e.target.value)} />
            <Button variant="outlined" component="label" startIcon={<UploadFileIcon />}>
              {file ? file.name : 'Choose PDF / DOCX'}
              <input type="file" hidden accept=".pdf,.docx" onChange={(e) => setFile(e.target.files?.[0] ?? null)} />
            </Button>
            <Button
              variant="contained"
              className="cp-gradient-btn"
              disabled={!file || uploadMutation.isPending}
              onClick={() => uploadMutation.mutate()}
              startIcon={uploadMutation.isPending ? <CircularProgress size={16} color="inherit" /> : undefined}
            >
              {uploadMutation.isPending ? 'Extracting Text...' : 'Upload & Extract Text'}
            </Button>
          </Box>
          {uploadMutation.isError && <Alert severity="error" className="mt-3">Upload failed. Ensure file is a valid PDF or DOCX with selectable text.</Alert>}
        </CardContent>
      </Card>

      {uploadMutation.isPending && (
        <PageLoader category="Resumes — Document Parser" message="Validating magic bytes and extracting resume text..." />
      )}
      {analyzeMutation.isPending && (
        <PageLoader category="Resumes — AI Intelligence" message="Analyzing skills, experience, projects, and improvement suggestions..." />
      )}
      {analyzeMutation.isError && <Alert severity="error">Resume analysis failed. Please retry.</Alert>}

      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Uploaded Resumes
          </Typography>
          {listQuery.isLoading && (
            <PageLoader category="Resumes" message="Loading uploaded resumes..." />
          )}
          <Stack spacing={1.5}>
            {listQuery.data?.map((r) => (
              <Box key={r.id} className="flex flex-wrap items-center justify-between gap-2 rounded border border-slate-200 p-3">
                <Box>
                  <Typography variant="subtitle2" sx={{ fontWeight: 600 }}>
                    {r.title} {r.isPrimary && <Chip label="Primary" color="primary" size="small" sx={{ ml: 1 }} />}
                  </Typography>
                  <Typography variant="caption" color="text.secondary">
                    {r.originalFileName} • Versions: {r.versionCount} • Score: {r.latestScore ?? 'Not analyzed'}
                  </Typography>
                </Box>
                <Box className="flex gap-2">
                  <Button size="small" variant="outlined" onClick={() => setSelectedId(r.id)}>Inspect</Button>
                  <Button
                    size="small"
                    variant="contained"
                    className="cp-gradient-btn"
                    startIcon={analyzeMutation.isPending && selectedId === r.id ? <CircularProgress size={14} color="inherit" /> : <AutoAwesomeIcon />}
                    disabled={analyzeMutation.isPending}
                    onClick={() => {
                      setSelectedId(r.id);
                      analyzeMutation.mutate(r.id);
                    }}
                  >
                    {analyzeMutation.isPending && selectedId === r.id ? 'Analyzing...' : 'Analyze'}
                  </Button>
                </Box>
              </Box>
            ))}
          </Stack>
        </CardContent>
      </Card>

      {detailQuery.isFetching && (
        <PageLoader category="Resumes" message="Loading resume analysis details..." />
      )}

      {detailQuery.data?.analysis && (
        <Card variant="outlined">
          <CardContent>
            <Typography variant="h6" sx={{ fontWeight: 700 }}>
              Analysis Score: {detailQuery.data.analysis.overallScore}/100 ({detailQuery.data.analysis.usedAI ? 'Ollama AI' : 'Deterministic Baseline'})
            </Typography>
            <Typography variant="body2" className="mt-2">{detailQuery.data.analysis.summary}</Typography>
            <Box className="mt-3 flex flex-wrap gap-1.5">
              {detailQuery.data.analysis.extractedSkills.map((s) => <Chip key={s} label={s} size="small" color="success" />)}
            </Box>
            {detailQuery.data.analysis.suggestions.length > 0 && (
              <Box className="mt-3">
                <Typography variant="subtitle2" sx={{ fontWeight: 600 }}>Suggestions</Typography>
                <ul className="list-disc pl-5 text-sm">
                  {detailQuery.data.analysis.suggestions.map((sg) => <li key={sg}>{sg}</li>)}
                </ul>
              </Box>
            )}
          </CardContent>
        </Card>
      )}
    </Stack>
  );
}