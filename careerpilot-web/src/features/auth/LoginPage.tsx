import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Alert, Box, Button, Card, CircularProgress, Container, Grid, TextField, Typography } from '@mui/material';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../../api/authApi';
import { useAuthStore } from '../../store/authStore';
import { AiHeroIllustration, AiNeuralLogo } from '../../components/AiVisuals';

const loginSchema = z.object({
  usernameOrEmail: z.string().min(1, 'Username or email is required.'),
  password: z.string().min(1, 'Password is required.'),
});

type LoginFormValues = z.infer<typeof loginSchema>;

export function LoginPage() {
  const [serverError, setServerError] = useState<string | null>(null);
  const navigate = useNavigate();
  const setAuth = useAuthStore((s) => s.setAuth);

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<LoginFormValues>({ resolver: zodResolver(loginSchema) });

  const onSubmit = async (values: LoginFormValues) => {
    setServerError(null);
    try {
      const response = await authApi.login(values);
      setAuth(response);
      navigate('/');
    } catch {
      setServerError('Invalid username/email or password.');
    }
  };

  return (
    <Box
      className="flex min-h-screen items-center py-8"
      sx={{ background: 'linear-gradient(135deg, #090d1a 0%, #171c36 50%, #f1f5f9 50%, #ffffff 100%)' }}
    >
      <Container maxWidth="md">
        <Card variant="outlined" sx={{ overflow: 'hidden', boxShadow: '0 20px 50px rgba(15,23,42,0.22)' }}>
          <Grid container>
            <Grid
              size={{ xs: 12, md: 5 }}
              sx={{
                background: 'linear-gradient(160deg, #0b1120 0%, #1e1b4b 70%, #0f172a 100%)',
                color: '#ffffff',
                p: 4,
                display: 'flex',
                flexDirection: 'column',
                justifyContent: 'space-between',
              }}
            >
              <Box className="flex items-center gap-2.5">
                <AiNeuralLogo size={36} />
                <Typography variant="h6" sx={{ fontWeight: 700, color: '#ffffff' }}>
                  CareerPilot AI
                </Typography>
              </Box>
              <Box className="my-4">
                <AiHeroIllustration />
                <Typography variant="h5" sx={{ fontWeight: 700, mt: 1 }}>
                  Your AI Career Copilot
                </Typography>
                <Typography variant="body2" sx={{ color: '#cbd5e1', mt: 1 }}>
                  Discover matched jobs, tailor resumes honestly, plan study sprints, and run AI mock interviews.
                </Typography>
              </Box>
              <Typography variant="caption" sx={{ color: '#94a3b8' }}>
                Powered by .NET 10, MySQL, & Local Qwen2.5 AI
              </Typography>
            </Grid>

            <Grid size={{ xs: 12, md: 7 }} sx={{ bgcolor: '#ffffff', p: 4 }}>
              <Typography variant="h5" sx={{ fontWeight: 700 }} gutterBottom>
                Welcome back
              </Typography>
              <Typography variant="body2" color="text.secondary" className="mb-4">
                Sign in with your username or email address.
              </Typography>

              {serverError && <Alert severity="error" className="mb-4">{serverError}</Alert>}

              <Box component="form" onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-3.5">
                <TextField
                  label="Username or Email"
                  fullWidth
                  {...register('usernameOrEmail')}
                  error={!!errors.usernameOrEmail}
                  helperText={errors.usernameOrEmail?.message}
                />
                <TextField
                  label="Password"
                  type="password"
                  fullWidth
                  {...register('password')}
                  error={!!errors.password}
                  helperText={errors.password?.message}
                />
                <Button
                  type="submit"
                  variant="contained"
                  size="large"
                  disabled={isSubmitting}
                  className="cp-gradient-btn mt-2"
                  startIcon={isSubmitting ? <CircularProgress size={18} color="inherit" /> : undefined}
                >
                  {isSubmitting ? 'Signing in...' : 'Sign In'}
                </Button>
              </Box>

              <Typography variant="body2" className="mt-5 text-center">
                New to CareerPilot AI? <Link to="/register" className="font-semibold text-indigo-600 underline">Create an account</Link>
              </Typography>
            </Grid>
          </Grid>
        </Card>
      </Container>
    </Box>
  );
}