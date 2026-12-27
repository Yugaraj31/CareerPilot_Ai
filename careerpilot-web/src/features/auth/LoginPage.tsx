import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Alert, Box, Button, Card, CardContent, Container, TextField, Typography } from '@mui/material';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../../api/authApi';
import { useAuthStore } from '../../store/authStore';

const loginSchema = z.object({
  email: z.string().email('Enter a valid email address.'),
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
      setServerError('Invalid email or password.');
    }
  };

  return (
    <Container maxWidth="xs" className="flex min-h-screen items-center py-8">
      <Card variant="outlined" className="w-full">
        <CardContent className="p-6">
          <Typography variant="h5" sx={{ fontWeight: 700 }} gutterBottom>
            Sign in to CareerPilot AI
          </Typography>
          <Typography variant="body2" color="text.secondary" className="mb-4">
            Discover Jobs. Apply Smarter. Prepare Better.
          </Typography>

          {serverError && <Alert severity="error" className="mb-4">{serverError}</Alert>}

          <Box component="form" onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-3">
            <TextField
              label="Email"
              type="email"
              fullWidth
              {...register('email')}
              error={!!errors.email}
              helperText={errors.email?.message}
            />
            <TextField
              label="Password"
              type="password"
              fullWidth
              {...register('password')}
              error={!!errors.password}
              helperText={errors.password?.message}
            />
            <Button type="submit" variant="contained" size="large" disabled={isSubmitting} className="mt-2">
              {isSubmitting ? 'Signing in...' : 'Sign In'}
            </Button>
          </Box>

          <Typography variant="body2" className="mt-4 text-center">
            New to CareerPilot AI? <Link to="/register" className="text-blue-700 underline">Create an account</Link>
          </Typography>
        </CardContent>
      </Card>
    </Container>
  );
}