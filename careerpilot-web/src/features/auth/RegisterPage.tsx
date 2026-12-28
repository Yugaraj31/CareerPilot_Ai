import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Alert, Box, Button, Card, CardContent, CircularProgress, Container, TextField, Typography } from '@mui/material';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../../api/authApi';
import { useAuthStore } from '../../store/authStore';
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
  const navigate = useNavigate();
  const setAuth = useAuthStore((s) => s.setAuth);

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
      sx={{ background: 'linear-gradient(135deg, #0b1120 0%, #1e1b4b 55%, #f4f6fb 55%, #ffffff 100%)' }}
    >
      <Container maxWidth="xs">
        <Card variant="outlined" sx={{ boxShadow: '0 20px 50px rgba(15,23,42,0.22)' }}>
          <CardContent className="p-6">
            <Box className="mb-4 flex items-center gap-2.5">
              <AiNeuralLogo size={34} />
              <Typography variant="h5" sx={{ fontWeight: 700 }}>
                Create Account
              </Typography>
            </Box>

            {serverError && <Alert severity="error" className="mb-4">{serverError}</Alert>}

            <Box component="form" onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-3">
              <TextField label="Full Name" fullWidth {...register('fullName')} error={!!errors.fullName} helperText={errors.fullName?.message} />
              <TextField label="Username (optional)" fullWidth {...register('userName')} error={!!errors.userName} helperText={errors.userName?.message} />
              <TextField label="Email" type="email" fullWidth {...register('email')} error={!!errors.email} helperText={errors.email?.message} />
              <TextField label="Password" type="password" fullWidth {...register('password')} error={!!errors.password} helperText={errors.password?.message} />
              <Button
                type="submit"
                variant="contained"
                size="large"
                disabled={isSubmitting}
                className="cp-gradient-btn mt-2"
                startIcon={isSubmitting ? <CircularProgress size={18} color="inherit" /> : undefined}
              >
                {isSubmitting ? 'Creating account...' : 'Register'}
              </Button>
            </Box>

            <Typography variant="body2" className="mt-4 text-center">
              Already registered? <Link to="/login" className="font-semibold text-indigo-600 underline">Sign in</Link>
            </Typography>
          </CardContent>
        </Card>
      </Container>
    </Box>
  );
}