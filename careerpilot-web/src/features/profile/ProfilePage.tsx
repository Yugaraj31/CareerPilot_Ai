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
  Divider,
  Grid,
  Link,
  MenuItem,
  Stack,
  TextField,
  Typography,
} from '@mui/material';
import EditIcon from '@mui/icons-material/Edit';
import { profileApi } from '../../api/profileApi';

const REMOTE_LABELS: Record<number, string> = {
  1: 'Any',
  2: 'Remote',
  3: 'Hybrid',
  4: 'Onsite',
};

export function ProfilePage() {
  const queryClient = useQueryClient();
  const profileQuery = useQuery({ queryKey: ['profile'], queryFn: profileApi.getProfile });

  const [isEditing, setIsEditing] = useState(false);
  const [savedNotice, setSavedNotice] = useState(false);

  const [fullName, setFullName] = useState('');
  const [currentJobTitle, setCurrentJobTitle] = useState('');
  const [totalExperienceYears, setTotalExperienceYears] = useState('');
  const [location, setLocation] = useState('');
  const [countryPreference, setCountryPreference] = useState('');
  const [gitHubUrl, setGitHubUrl] = useState('');
  const [linkedInUrl, setLinkedInUrl] = useState('');
  const [summary, setSummary] = useState('');
  const [noticePeriodDays, setNoticePeriodDays] = useState('');
  const [remotePreference, setRemotePreference] = useState(1);
  const [newSkill, setNewSkill] = useState('');

  const openEditMode = () => {
    const p = profileQuery.data;
    if (p) {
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
    }
    setSavedNotice(false);
    setIsEditing(true);
  };

  const clearFormFields = () => {
    setCurrentJobTitle('');
    setTotalExperienceYears('0');
    setLocation('');
    setCountryPreference('');
    setGitHubUrl('');
    setLinkedInUrl('');
    setSummary('');
    setNoticePeriodDays('');
    setRemotePreference(1);
  };

  const saveMutation = useMutation({
    mutationFn: () =>
      profileApi.updateProfile({
        fullName: fullName.trim() || profileQuery.data?.fullName || '',
        currentJobTitle: currentJobTitle.trim() || null,
        totalExperienceYears: Number(totalExperienceYears) || 0,
        location: location.trim() || null,
        countryPreference: countryPreference.trim() || null,
        gitHubUrl: gitHubUrl.trim() || null,
        linkedInUrl: linkedInUrl.trim() || null,
        summary: summary.trim() || null,
        preferences: {
          expectedSalary: profileQuery.data?.preferences.expectedSalary ?? null,
          salaryCurrency: profileQuery.data?.preferences.salaryCurrency ?? 'USD',
          noticePeriodDays: noticePeriodDays ? Number(noticePeriodDays) : null,
          preferredJobLocations: location.trim() || null,
          preferredEmploymentType: 1,
          remotePreference,
        },
      }),
    onSuccess: () => {
      setIsEditing(false);
      setSavedNotice(true);
      clearFormFields();
      queryClient.invalidateQueries({ queryKey: ['profile'] });
    },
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

  const p = profileQuery.data!;

  return (
    <Stack spacing={3}>
      <Card variant="outlined">
        <CardContent>
          <Box className="mb-3 flex flex-wrap items-center justify-between gap-2">
            <Typography variant="h6" sx={{ fontWeight: 700 }}>
              Candidate Profile & Preferences
            </Typography>
            {!isEditing && (
              <Button variant="outlined" startIcon={<EditIcon />} onClick={openEditMode}>
                Edit Profile
              </Button>
            )}
          </Box>

          {savedNotice && !isEditing && (
            <Alert severity="success" className="mb-4" onClose={() => setSavedNotice(false)}>
              Profile saved successfully.
            </Alert>
          )}

          {!isEditing ? (
            <Stack spacing={2}>
              <Grid container spacing={2}>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <Typography variant="caption" color="text.secondary">Full Name</Typography>
                  <Typography variant="body1" sx={{ fontWeight: 600 }}>{p.fullName}</Typography>
                </Grid>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <Typography variant="caption" color="text.secondary">Current Job Title</Typography>
                  <Typography variant="body1" sx={{ fontWeight: 600 }}>{p.currentJobTitle || 'Not set'}</Typography>
                </Grid>
                <Grid size={{ xs: 6, sm: 3 }}>
                  <Typography variant="caption" color="text.secondary">Experience</Typography>
                  <Typography variant="body2">{p.totalExperienceYears} years</Typography>
                </Grid>
                <Grid size={{ xs: 6, sm: 3 }}>
                  <Typography variant="caption" color="text.secondary">Location</Typography>
                  <Typography variant="body2">{p.location || 'Not set'}</Typography>
                </Grid>
                <Grid size={{ xs: 6, sm: 3 }}>
                  <Typography variant="caption" color="text.secondary">Country Preference</Typography>
                  <Typography variant="body2">{p.countryPreference || 'Not set'}</Typography>
                </Grid>
                <Grid size={{ xs: 6, sm: 3 }}>
                  <Typography variant="caption" color="text.secondary">Notice Period / Mode</Typography>
                  <Typography variant="body2">
                    {p.preferences.noticePeriodDays != null ? `${p.preferences.noticePeriodDays} days` : 'Not set'} •{' '}
                    {REMOTE_LABELS[p.preferences.remotePreference] ?? 'Any'}
                  </Typography>
                </Grid>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <Typography variant="caption" color="text.secondary" sx={{ display: 'block' }}>GitHub</Typography>
                  {p.gitHubUrl ? (
                    <Link href={p.gitHubUrl} target="_blank" rel="noopener noreferrer">{p.gitHubUrl}</Link>
                  ) : (
                    <Typography variant="body2" color="text.secondary">Not set</Typography>
                  )}
                </Grid>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <Typography variant="caption" color="text.secondary" sx={{ display: 'block' }}>LinkedIn</Typography>
                  {p.linkedInUrl ? (
                    <Link href={p.linkedInUrl} target="_blank" rel="noopener noreferrer">{p.linkedInUrl}</Link>
                  ) : (
                    <Typography variant="body2" color="text.secondary">Not set</Typography>
                  )}
                </Grid>
              </Grid>

              <Divider />

              <Box>
                <Typography variant="caption" color="text.secondary" sx={{ display: 'block', mb: 0.5 }}>
                  Professional Summary
                </Typography>
                <Typography variant="body2" sx={{ whiteSpace: 'pre-line' }}>
                  {p.summary || 'No summary added yet. Click "Edit Profile" to add your career summary.'}
                </Typography>
              </Box>
            </Stack>
          ) : (
            <Box>
              {saveMutation.isError && (
                <Alert severity="error" className="mb-3">
                  Failed to save profile. Ensure GitHub/LinkedIn URLs start with https:// or http://.
                </Alert>
              )}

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

              <Box className="mt-4 flex flex-wrap gap-2">
                <Button variant="contained" onClick={() => saveMutation.mutate()} disabled={saveMutation.isPending}>
                  {saveMutation.isPending ? 'Saving...' : 'Save Changes'}
                </Button>
                <Button variant="outlined" onClick={clearFormFields} disabled={saveMutation.isPending}>
                  Clear Fields
                </Button>
                <Button variant="text" onClick={() => setIsEditing(false)} disabled={saveMutation.isPending}>
                  Cancel
                </Button>
              </Box>
            </Box>
          )}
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
            {p.skills.map((s) => (
              <Chip key={s.id} label={s.name} onDelete={() => deleteSkillMutation.mutate(s.id)} />
            ))}
          </Box>
        </CardContent>
      </Card>
    </Stack>
  );
}