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
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import { applicationsApi, jobsApi } from '../../api/careerpilotApi';
import { PageLoader } from '../../components/PageLoader';

const STATUS_LABELS: Record<number, string> = {
  1: 'Saved', 2: 'Interested', 3: 'ReadyToApply', 4: 'Applied',
  5: 'ApplicationReceived', 6: 'UnderReview', 7: 'Shortlisted', 8: 'Assessment',
  9: 'InterviewScheduled', 10: 'InterviewCompleted', 11: 'OfferReceived',
  12: 'Rejected', 13: 'Withdrawn', 14: 'NoResponse',
};

export function ApplicationsPage() {
  const queryClient = useQueryClient();
  const [selectedJobId, setSelectedJobId] = useState('');
  const [selectedAppId, setSelectedAppId] = useState<string | null>(null);
  const [nextStatus, setNextStatus] = useState(7);

  const jobsQuery = useQuery({ queryKey: ['jobs', '', false], queryFn: () => jobsApi.list('', false) });
  const appsQuery = useQuery({ queryKey: ['applications'], queryFn: applicationsApi.list });
  const detailQuery = useQuery({
    queryKey: ['application', selectedAppId],
    queryFn: () => applicationsApi.getById(selectedAppId!),
    enabled: !!selectedAppId,
  });

  const createMutation = useMutation({
    mutationFn: () => applicationsApi.create({ jobPostingId: selectedJobId, initialStatus: 3 }),
    onSuccess: (created) => {
      setSelectedAppId(created.id);
      queryClient.invalidateQueries({ queryKey: ['applications'] });
    },
  });

  const statusMutation = useMutation({
    mutationFn: () =>
      applicationsApi.updateStatus(selectedAppId!, {
        status: nextStatus,
        submissionVerified: nextStatus >= 4,
      }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['applications'] });
      queryClient.invalidateQueries({ queryKey: ['application', selectedAppId] });
    },
  });

  const requestApprovalMutation = useMutation({
    mutationFn: () => applicationsApi.requestApproval(selectedAppId!),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['application', selectedAppId] }),
  });

  const decideMutation = useMutation({
    mutationFn: (approvalId: string) => applicationsApi.decideApproval(selectedAppId!, approvalId, true),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['applications'] });
      queryClient.invalidateQueries({ queryKey: ['application', selectedAppId] });
    },
  });

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Track New Job Application
          </Typography>
          <Box className="flex flex-wrap gap-2">
            <TextField select size="small" label="Select Job" value={selectedJobId} onChange={(e) => setSelectedJobId(e.target.value)} sx={{ minWidth: 280 }}>
              {jobsQuery.data?.items.map((j) => (
                <MenuItem key={j.id} value={j.id}>{j.companyName} — {j.title}</MenuItem>
              ))}
            </TextField>
            <Button
              variant="contained"
              className="cp-gradient-btn"
              disabled={!selectedJobId || createMutation.isPending}
              onClick={() => createMutation.mutate()}
              startIcon={createMutation.isPending ? <CircularProgress size={16} color="inherit" /> : undefined}
            >
              {createMutation.isPending ? 'Creating...' : 'Create Application'}
            </Button>
          </Box>
          {createMutation.isError && <Alert severity="warning" className="mt-2">Application already exists for this job.</Alert>}
        </CardContent>
      </Card>

      {appsQuery.isLoading ? (
        <PageLoader category="Applications Tracker" message="Loading tracked job applications..." />
      ) : (
        <Card variant="outlined">
          <CardContent>
            <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
              Applications ({appsQuery.data?.totalCount ?? 0})
            </Typography>
            <Stack spacing={1.5}>
              {appsQuery.data?.items.map((a) => (
                <Box key={a.id} className="flex flex-wrap items-center justify-between gap-2 rounded border border-slate-200 p-3">
                  <Box>
                    <Typography variant="subtitle1" sx={{ fontWeight: 600 }}>{a.jobTitle} — {a.companyName}</Typography>
                    <Chip label={STATUS_LABELS[a.status] ?? a.status} size="small" color={a.submissionVerified ? 'success' : 'default'} />
                  </Box>
                  <Button size="small" variant="outlined" onClick={() => setSelectedAppId(a.id)}>Manage</Button>
                </Box>
              ))}
            </Stack>
          </CardContent>
        </Card>
      )}

      {detailQuery.isFetching && (
        <PageLoader category="Applications Tracker" message="Loading application timeline and approvals..." />
      )}

      {detailQuery.data && (
        <Card variant="outlined">
          <CardContent>
            <Typography variant="h6" sx={{ fontWeight: 700 }}>
              {detailQuery.data.jobTitle} ({STATUS_LABELS[detailQuery.data.status]})
            </Typography>

            <Box className="mt-3 flex flex-wrap gap-2">
              <TextField select size="small" label="Update Status" value={nextStatus} onChange={(e) => setNextStatus(Number(e.target.value))}>
                {Object.entries(STATUS_LABELS).map(([k, v]) => (
                  <MenuItem key={k} value={Number(k)}>{v}</MenuItem>
                ))}
              </TextField>
              <Button
                variant="contained"
                className="cp-gradient-btn"
                disabled={statusMutation.isPending}
                onClick={() => statusMutation.mutate()}
                startIcon={statusMutation.isPending ? <CircularProgress size={16} color="inherit" /> : undefined}
              >
                {statusMutation.isPending ? 'Updating...' : 'Update Status'}
              </Button>
              <Button
                variant="outlined"
                disabled={requestApprovalMutation.isPending}
                onClick={() => requestApprovalMutation.mutate()}
                startIcon={requestApprovalMutation.isPending ? <CircularProgress size={16} /> : undefined}
              >
                {requestApprovalMutation.isPending ? 'Preparing...' : 'Request Submission Approval'}
              </Button>
            </Box>

            {detailQuery.data.approvals.filter((ap) => ap.status === 1).map((ap) => (
              <Alert key={ap.id} severity="info" className="mt-3">
                <Typography variant="body2">{ap.instructions}</Typography>
                <Button
                  size="small"
                  variant="contained"
                  className="mt-2"
                  disabled={decideMutation.isPending}
                  onClick={() => decideMutation.mutate(ap.id)}
                >
                  Confirm I Submitted Manually
                </Button>
              </Alert>
            ))}

            <Typography variant="subtitle2" sx={{ fontWeight: 700, mt: 3 }}>Audit Timeline</Typography>
            <ul className="mt-1 list-disc pl-5 text-sm text-slate-700">
              {detailQuery.data.events.map((ev) => (
                <li key={ev.id}>{ev.eventTitle} ({new Date(ev.occurredAtUtc).toLocaleString()})</li>
              ))}
            </ul>
          </CardContent>
        </Card>
      )}
    </Stack>
  );
}