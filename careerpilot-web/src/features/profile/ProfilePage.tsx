import { useEffect, useState } from 'react';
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
import { profileApi } from '../../api/profileApi';

export function ProfilePage() {
  const queryClient = useQueryClient();
  const profileQuery = useQuery({ queryKey: ['profile'], queryFn: profileApi.getProfile });

  const [fullName, setFullName] = useState('');
  const [currentJobTitle, setCurrentJobTitle] = useState('');
  const [totalExperienceYears, setTotalExperienceYears] = useState('3.5');
  const [location, setLocation] = useState('');
  const [countryPreference, setCountryPreference] = useState('');
  const [gitHubUrl, setGitHubUrl] = useState('');
  const [linkedInUrl, setLinkedInUrl] = useState('');
  const [summary, setSummary] = useState('');
  const [noticePeriodDays, setNoticePeriodDays] = useState('30');
  const [remotePreference, setRemotePreference] = useState(1);
  const [newSkill, setNewSkill] = useState('');

  useEffect(() => {
    if (!profileQuery.data) return;
    const p = profileQuery.data;
    setFullName(p.fullName);
    setCurrentJobTitle(p.currentJobTitle ?? '');
    setTotalExperienceYears(String(p.totalExperienceYears));
    setLocation(p.location ?? '');
    setCountryPreference(p.countryPreference ?? '');
    setGitHubUrl(p.gitHubUrl ?? '');
    setLinkedInUrl(p.linkedInUrl ?? '');
    setSummary(p.summary ?? '');
    setNoticePeriodDays(p.preferences.noticePeriodDays != null ? String(p.preferences.noticePeriodDays) : '');
    setRemotePreference(p.preferences.remotePreference);
  }, [profileQuery.data]);

  const saveMutation = useMutation({
    mutationFn: () =>
      profileApi.updateProfile({
        fullName,
        currentJobTitle,
        totalExperienceYears: Number(totalExperienceYears) || 0,
        location,
        countryPreference,
        gitHubUrl: gitHubUrl || null,
        linkedInUrl: linkedInUrl || null,
        summary,
        preferences: {
          expectedSalary: profileQuery.data?.preferences.expectedSalary ?? null,
          salaryCurrency: profileQuery.data?.preferences.salaryCurrency ?? 'USD',
          noticePeriodDays: noticePeriodDays ? Number(noticePeriodDays) : null,
          preferredJobLocations: location,
          preferredEmploymentType: 1,
          remotePreference,
        },
      }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['profile'] }),
  });

  const addSkillMutation = useMutation({
    mutationFn: () => profileApi.addSkill({ name: newSkill.trim(), proficiency: 3 }),
    onSuccess: () => {
      setNewSkill('');
      queryClient.invalidateQueries({ queryKey: ['profile'] });
    },
  });

  const deleteSkillMutation = useMutation({
    mutationFn: profileApi.deleteSkill,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['profile'] }),
  });

  if (profileQuery.isLoading) return <CircularProgress />;
  if (profileQuery.isError) return <Alert severity="error">Failed to load candidate profile.</Alert>;

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Candidate Profile & Preferences
          </Typography>
          {saveMutation.isSuccess && <Alert severity="success" className="mb-3">Profile saved.</Alert>}
          {saveMutation.isError && <Alert severity="error" className="mb-3">Failed to save profile. Check URL fields.</Alert>}

          <Grid container spacing={2} className="mt-1">
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField label="Full Name" fullWidth value={fullName} onChange={(e) => setFullName(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField label="Current Job Title" fullWidth value={currentJobTitle} onChange={(e) => setCurrentJobTitle(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField label="Experience (Years)" type="number" fullWidth value={totalExperienceYears} onChange={(e) => setTotalExperienceYears(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField label="Location" fullWidth value={location} onChange={(e) => setLocation(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField label="Country Preference" fullWidth value={countryPreference} onChange={(e) => setCountryPreference(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField label="Notice Period (Days)" type="number" fullWidth value={noticePeriodDays} onChange={(e) => setNoticePeriodDays(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField select label="Remote Preference" fullWidth value={remotePreference} onChange={(e) => setRemotePreference(Number(e.target.value))}>
                <MenuItem value={1}>Any</MenuItem>
                <MenuItem value={2}>Remote</MenuItem>
                <MenuItem value={3}>Hybrid</MenuItem>
                <MenuItem value={4}>Onsite</MenuItem>
              </TextField>
            </Grid>
            <Grid size={{ xs: 12, sm: 4 }}>
              <TextField label="GitHub URL" fullWidth value={gitHubUrl} onChange={(e) => setGitHubUrl(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12, sm: 6 }}>
              <TextField label="LinkedIn URL" fullWidth value={linkedInUrl} onChange={(e) => setLinkedInUrl(e.target.value)} />
            </Grid>
            <Grid size={{ xs: 12 }}>
              <TextField label="Professional Summary" multiline minRows={3} fullWidth value={summary} onChange={(e) => setSummary(e.target.value)} />
            </Grid>
          </Grid>

          <Button variant="contained" className="mt-4" onClick={() => saveMutation.mutate()} disabled={saveMutation.isPending}>
            {saveMutation.isPending ? 'Saving...' : 'Save Profile'}
          </Button>
        </CardContent>
      </Card>

      <Card variant="outlined">
        <CardContent>
          <Typography variant="h6" sx={{ fontWeight: 700 }} gutterBottom>
            Technical Skills
          </Typography>
          <Box className="mb-3 flex gap-2">
            <TextField
              size="small"
              label="Add skill (e.g., C#, ASP.NET Core, React)"
              value={newSkill}
              onChange={(e) => setNewSkill(e.target.value)}
              fullWidth
            />
            <Button variant="outlined" onClick={() => newSkill.trim() && addSkillMutation.mutate()} disabled={addSkillMutation.isPending}>
              Add
            </Button>
          </Box>
          <Box className="flex flex-wrap gap-2">
            {profileQuery.data?.skills.map((s) => (
              <Chip key={s.id} label={s.name} onDelete={() => deleteSkillMutation.mutate(s.id)} />
            ))}
          </Box>
        </CardContent>
      </Card>
    </Stack>
  );
}