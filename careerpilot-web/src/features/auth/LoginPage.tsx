import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import {
  Alert,
  Box,
  Button,
  Card,
  CircularProgress,
  Container,
  Grid,
  IconButton,
  InputAdornment,
  TextField,
  Tooltip,
  Typography,
} from '@mui/material';
import PersonIcon from '@mui/icons-material/Person';
import LockOutlinedIcon from '@mui/icons-material/LockOutlined';
import VisibilityIcon from '@mui/icons-material/Visibility';
import VisibilityOffIcon from '@mui/icons-material/VisibilityOff';
import LightModeIcon from '@mui/icons-material/LightMode';
import DarkModeIcon from '@mui/icons-material/DarkMode';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../../api/authApi';
import { useAuthStore } from '../../store/authStore';
import { useThemeStore } from '../../store/themeStore';
import { AiNeuralLogo, AstraSpaceOrb } from '../../components/AiVisuals';

const loginSchema = z.object({
  usernameOrEmail: z.string().min(1, 'Username or email is required.'),
  password: z.string().min(1, 'Password is required.'),
});

type LoginFormValues = z.infer<typeof loginSchema>;

export function LoginPage() {
  const [serverError, setServerError] = useState<string | null>(null);
  const [showPassword, setShowPassword] = useState(false);
  const navigate = useNavigate();
  const setAuth = useAuthStore((s) => s.setAuth);
  const { mode, toggleMode } = useThemeStore();

  const inputSurfaceSx = {
    borderRadius: 3,
    bgcolor: mode === 'dark' ? '#0f172a' : '#f8fafc',
    overflow: 'hidden',
    '& input': {
      border: '0 !important',
      outline: 'none !important',
      boxShadow: 'none !important',
      borderRadius: '0 !important',
      background: 'transparent',
    },
  };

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
      sx={{
        background:
          mode === 'dark'
            ? 'var(--cp-astra-space)'
            : 'radial-gradient(circle at 15% 20%, rgba(99, 102, 241, 0.16), transparent 45%), radial-gradient(circle at 85% 80%, rgba(6, 182, 212, 0.16), transparent 45%), #eef2ff',
      }}
    >
      <Container maxWidth="md">
        <Card
          variant="outlined"
          sx={{
            overflow: 'hidden',
            borderRadius: 4,
            borderColor: mode === 'dark' ? 'rgba(99, 102, 241, 0.35)' : 'rgba(99, 102, 241, 0.2)',
            boxShadow: '0 24px 64px rgba(5, 8, 22, 0.42)',
          }}
        >
          <Grid container>
            <Grid
              size={{ xs: 12, md: 5 }}
              sx={{
                background:
                  'radial-gradient(circle at 30% 25%, rgba(139, 92, 246, 0.4), transparent 55%), radial-gradient(circle at 80% 80%, rgba(6, 182, 212, 0.3), transparent 50%), linear-gradient(160deg, #060918 0%, #161844 65%, #09152b 100%)',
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

              <Box className="my-5 text-center">
                <AstraSpaceOrb />
                <Typography variant="h5" sx={{ fontWeight: 800, letterSpacing: 0.4, mt: 1 }}>
                  SMART AI COPILOT
                </Typography>
                <Typography variant="body2" sx={{ color: '#cbd5e1', mt: 1 }}>
                  Intelligent job discovery, honest resume tailoring, adaptive study sprints, and AI mock interviews.
                </Typography>
              </Box>

              <Typography variant="caption" sx={{ color: '#94a3b8', textAlign: 'center', display: 'block' }}>
                Discover Jobs • Apply Smarter • Get Interview Ready
              </Typography>
            </Grid>

            <Grid
              size={{ xs: 12, md: 7 }}
              sx={{
                bgcolor: 'background.paper',
                p: { xs: 3.5, sm: 5 },
              }}
            >
              <Box className="mb-1 flex items-center justify-between">
                <Typography variant="h5" sx={{ fontWeight: 700 }}>
                  Welcome Back
                </Typography>
                <Tooltip title={mode === 'dark' ? 'Switch to Light Mode' : 'Switch to Astra Dark Mode'}>
                  <IconButton onClick={toggleMode} size="small">
                    {mode === 'dark' ? <LightModeIcon fontSize="small" /> : <DarkModeIcon fontSize="small" />}
                  </IconButton>
                </Tooltip>
              </Box>
              <Typography variant="body2" color="text.secondary" sx={{ mb: 3.5 }}>
                Sign in with your username or email address to continue.
              </Typography>

              {serverError && <Alert severity="error" sx={{ mb: 3 }}>{serverError}</Alert>}

              <Box component="form" onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-4">
                <Box>
                  <Typography variant="caption" sx={{ fontWeight: 600, display: 'block', mb: 1 }}>
                    Username or Email
                  </Typography>
                  <TextField
                    placeholder="Enter your username or email"
                    fullWidth
                    {...register('usernameOrEmail')}
                    error={!!errors.usernameOrEmail}
                    helperText={errors.usernameOrEmail?.message}
                    slotProps={{
                      input: {
                        startAdornment: (
                          <InputAdornment position="start">
                            <PersonIcon fontSize="small" color="action" />
                          </InputAdornment>
                        ),
                        sx: inputSurfaceSx,
                      },
                    }}
                  />
                </Box>

                <Box>
                  <Typography variant="caption" sx={{ fontWeight: 600, display: 'block', mb: 1 }}>
                    Password
                  </Typography>
                  <TextField
                    placeholder="Enter your password"
                    type={showPassword ? 'text' : 'password'}
                    fullWidth
                    {...register('password')}
                    error={!!errors.password}
                    helperText={errors.password?.message}
                    slotProps={{
                      input: {
                        startAdornment: (
                          <InputAdornment position="start">
                            <LockOutlinedIcon fontSize="small" color="action" />
                          </InputAdornment>
                        ),
                        endAdornment: (
                          <InputAdornment position="end">
                            <IconButton
                              aria-label={showPassword ? 'Hide password' : 'Show password'}
                              onClick={() => setShowPassword((prev) => !prev)}
                              edge="end"
                              size="small"
                            >
                              {showPassword ? (
                                <VisibilityOffIcon fontSize="small" />
                              ) : (
                                <VisibilityIcon fontSize="small" />
                              )}
                            </IconButton>
                          </InputAdornment>
                        ),
                        sx: inputSurfaceSx,
                      },
                    }}
                  />
                </Box>

                <Button
                  type="submit"
                  variant="contained"
                  size="large"
                  disabled={isSubmitting}
                  className="cp-gradient-btn"
                  sx={{ mt: 1, py: 1.35, borderRadius: 99 }}
                  startIcon={isSubmitting ? <CircularProgress size={18} color="inherit" /> : undefined}
                >
                  {isSubmitting ? 'Signing in...' : 'Sign In'}
                </Button>
              </Box>

              <Typography variant="body2" color="text.secondary" sx={{ mt: 3.5, textAlign: 'center' }}>
                Don&apos;t have an account?{' '}
                <Link to="/register" className="font-semibold text-indigo-400 underline">
                  Register
                </Link>
              </Typography>
            </Grid>
          </Grid>
        </Card>
      </Container>
    </Box>
  );
}