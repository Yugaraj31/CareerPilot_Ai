import { Box, Card, CardContent, CircularProgress, LinearProgress, Typography } from '@mui/material';
import { AiNeuralLogo } from './AiVisuals';

interface PageLoaderProps {
  category: string;
  message: string;
}

export function PageLoader({ category, message }: PageLoaderProps) {
  return (
    <Card
      variant="outlined"
      sx={{
        background: 'linear-gradient(135deg, #0f172a 0%, #1e1b4b 100%)',
        color: '#ffffff',
        border: '1px solid rgba(99, 102, 241, 0.35)',
      }}
    >
      <CardContent>
        <Box className="flex items-center gap-3">
          <AiNeuralLogo size={40} />
          <Box className="flex-1">
            <Typography variant="subtitle1" sx={{ fontWeight: 700, color: '#ffffff' }}>
              {category}
            </Typography>
            <Typography variant="body2" sx={{ color: '#cbd5e1' }}>
              {message}
            </Typography>
          </Box>
          <CircularProgress size={26} sx={{ color: '#38bdf8' }} />
        </Box>
        <LinearProgress
          sx={{
            mt: 2,
            height: 6,
            borderRadius: 3,
            bgcolor: 'rgba(255,255,255,0.12)',
            '& .MuiLinearProgress-bar': {
              background: 'linear-gradient(90deg, #6366f1, #06b6d4)',
            },
          }}
        />
      </CardContent>
    </Card>
  );
}