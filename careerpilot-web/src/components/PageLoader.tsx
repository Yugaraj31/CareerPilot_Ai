import { Box, Typography } from '@mui/material';

interface PageLoaderProps {
  category: string;
  message: string;
}

export function PageLoader({ category, message }: PageLoaderProps) {
  return (
    <Box className="flex items-center justify-center py-5">
      <Box
        sx={{
          display: 'inline-flex',
          alignItems: 'center',
          gap: 1.75,
          px: 2.5,
          py: 1.25,
          borderRadius: 99,
          border: '1px solid',
          borderColor: 'divider',
          bgcolor: 'background.paper',
          boxShadow: '0 4px 18px rgba(99, 102, 241, 0.14)',
        }}
      >
        <Box className="cp-astra-spinner" />
        <Box>
          <Typography variant="caption" sx={{ fontWeight: 700, display: 'block', lineHeight: 1.2 }}>
            {category}
          </Typography>
          <Typography variant="caption" color="text.secondary" sx={{ display: 'block', lineHeight: 1.2 }}>
            {message}
          </Typography>
        </Box>
      </Box>
    </Box>
  );
}