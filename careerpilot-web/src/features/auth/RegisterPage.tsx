import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import {
  Alert,
  Box,
  Button,
  Card,
  CardContent,
  CircularProgress,
  Container,
  IconButton,
  InputAdornment,
  TextField,
  Tooltip,
  Typography,
} from '@mui/material';
import VisibilityIcon from '@mui/icons-material/Visibility';
import VisibilityOffIcon from '@mui/icons-material/VisibilityOff';
import LightModeIcon from '@mui/icons-material/LightMode';
import DarkModeIcon from '@mui/icons-material/DarkMode';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../../api/authApi';
import { useAuthStore } from '../../store/authStore';
import { useThemeStore } from '../../store/themeStore';
import { AiNeuralLogo } from '../../components/AiVisuals';

const registerSchema = z.object({
  fullName: z.string().min(2, 'Full name is required.').max(150),
  userName: z.string().max(100).optional(),
  email: z.string().email('Enter a valid email address.'),
  password: z
    .string()
    .min(8, 'Minimum 8 characters.')
    .regex(/[A-Z]/, 'Include at least one uppercase letter.')
    .regex(/[a-z]/, 'Include at least one lowercase letter.')
    .regex(/[0-9]/, 'Include at least one digit.')
    .regex(/[^a-zA-Z0-9]/, 'Include at least one special character.'),
});

type RegisterFormValues = z.infer<typeof registerSchema>;

export function RegisterPage() {
  const [serverError, setServerError] = useState<string | null>(null);
  const [showPassword, setShowPassword] = useState(false);
  const navigate = useNavigate();
  const setAuth = useAuthStore((s) => s.setAuth);
  const { mode, toggleMode } = useThemeStore();

  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<RegisterFormValues>({ resolver: zodResolver(registerSchema) });

  const onSubmit = async (values: RegisterFormValues) => {
    setServerError(null);
    try {
      const response = await authApi.register({
        fullName: values.fullName,
        userName: values.userName?.trim() || undefined,
        email: values.email,
        password: values.password,
      });
      setAuth(response);
      navigate('/profile');
    } catch {
      setServerError('Registration failed. Email or username may already be in use.');
    }
  };

  return (
    <Box
      className="flex min-h-screen items-center py-8"
      sx={{
        background:
          mode === 'dark'
            ? 'var(--cp-astra-space)'
            : 'radial-gradient(circle at 15% 20%, rgba(99, 102, 241, 0.16), transparent 45%), #eef2ff',
      }}
    >
      <Container maxWidth="xs">
        <Card
          variant="outlined"
          sx={{
            borderRadius: 4,
            borderColor: mode === 'dark' ? 'rgba(99, 102, 241, 0.35)' : 'rgba(99, 102, 241, 0.2)',
            boxShadow: '0 24px 64px rgba(5, 8, 22, 0.42)',
          }}
        >
          <CardContent className="p-6">
            <Box className="mb-4 flex items-center justify-between">
              <Box className="flex items-center gap-2.5">
                <AiNeuralLogo size={34} />
                <Typography variant="h5" sx={{ fontWeight: 700 }}>
                  Create Account
                </Typography>
              </Box>
              <Tooltip title={mode === 'dark' ? 'Switch to Light Mode' : 'Switch to Astra Dark Mode'}>
                <IconButton onClick={toggleMode} size="small">
                  {mode === 'dark' ? <LightModeIcon fontSize="small" /> : <DarkModeIcon fontSize="small" />}
                </IconButton>
              </Tooltip>
            </Box>

            {serverError && <Alert severity="error" sx={{ mb: 2.5 }}>{serverError}</Alert>}

            <Box component="form" onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-3">
              <Box>
                <Typography variant="caption" sx={{ fontWeight: 600, display: 'block', mb: 0.75 }}>Full Name</Typography>
                <TextField placeholder="Enter your full name" fullWidth {...register('fullName')} error={!!errors.fullName} helperText={errors.fullName?.message} />
              </Box>
              <Box>
                <Typography variant="caption" sx={{ fontWeight: 600, display: 'block', mb: 0.75 }}>Username (optional)</Typography>
                <TextField placeholder="Choose a username" fullWidth {...register('userName')} error={!!errors.userName} helperText={errors.userName?.message} />
              </Box>
              <Box>
                <Typography variant="caption" sx={{ fontWeight: 600, display: 'block', mb: 0.75 }}>Email</Typography>
                <TextField placeholder="you@example.com" type="email" fullWidth {...register('email')} error={!!errors.email} helperText={errors.email?.message} />
              </Box>
              <Box>
                <Typography variant="caption" sx={{ fontWeight: 600, display: 'block', mb: 0.75 }}>Password</Typography>
                <TextField
                  placeholder="Min 8 chars, upper, lower, digit, symbol"
                  type={showPassword ? 'text' : 'password'}
                  fullWidth
                  {...register('password')}
                  error={!!errors.password}
                  helperText={errors.password?.message}
                  slotProps={{
                    input: {
                      endAdornment: (
                        <InputAdornment position="end">
                          <IconButton onClick={() => setShowPassword(!showPassword)} edge="end" size="small">
                            {showPassword ? <VisibilityOffIcon fontSize="small" /> : <VisibilityIcon fontSize="small" />}
                          </IconButton>
                        </InputAdornment>
                      ),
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
                sx={{ mt: 1, py: 1.25, borderRadius: 99 }}
                startIcon={isSubmitting ? <CircularProgress size={18} color="inherit" /> : undefined}
              >
                {isSubmitting ? 'Creating account...' : 'Register'}
              </Button>
            </Box>

            <Typography variant="body2" color="text.secondary" sx={{ mt: 3, textAlign: 'center' }}>
              Already registered?{' '}
              <Link to="/login" className="font-semibold text-indigo-400 underline">
                Sign in
              </Link>
            </Typography>
          </CardContent>
        </Card>
      </Container>
    </Box>
  );
}