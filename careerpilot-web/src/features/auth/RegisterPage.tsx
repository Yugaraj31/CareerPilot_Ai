import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { Alert, Box, Button, Card, CardContent, Container, TextField, Typography } from '@mui/material';
import { Link, useNavigate } from 'react-router-dom';
import { authApi } from '../../api/authApi';
import { useAuthStore } from '../../store/authStore';

const registerSchema = z.object({
  fullName: z.string().min(2, 'Full name is required.').max(150),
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
      const response = await authApi.register(values);
      setAuth(response);
      navigate('/profile');
    } catch {
      setServerError('Registration failed. Email may already be in use.');
    }
  };

  return (
    <Container maxWidth="xs" className="flex min-h-screen items-center py-8">
      <Card variant="outlined" className="w-full">
        <CardContent className="p-6">
          <Typography variant="h5" sx={{ fontWeight: 700 }} gutterBottom>
            Create Account
          </Typography>
          {serverError && <Alert severity="error" className="mb-4">{serverError}</Alert>}

          <Box component="form" onSubmit={handleSubmit(onSubmit)} className="flex flex-col gap-3">
            <TextField
              label="Full Name"
              fullWidth
              {...register('fullName')}
              error={!!errors.fullName}
              helperText={errors.fullName?.message}
            />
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
              {isSubmitting ? 'Creating account...' : 'Register'}
            </Button>
          </Box>

          <Typography variant="body2" className="mt-4 text-center">
            Already registered? <Link to="/login" className="text-blue-700 underline">Sign in</Link>
          </Typography>
        </CardContent>
      </Card>
    </Container>
  );
}