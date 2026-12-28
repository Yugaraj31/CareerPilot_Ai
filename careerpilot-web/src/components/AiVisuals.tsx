import { Box } from '@mui/material';

export function AiNeuralLogo({ size = 36 }: { size?: number }) {
  return (
    <Box
      sx={{
        width: size,
        height: size,
        borderRadius: 2,
        background: 'linear-gradient(135deg, #4f46e5 0%, #06b6d4 100%)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        flexShrink: 0,
        boxShadow: '0 4px 14px rgba(79, 70, 229, 0.35)',
      }}
    >
      <svg width={size * 0.62} height={size * 0.62} viewBox="0 0 24 24" fill="none">
        <path
          d="M12 2L14.6 8.6L21 11.2L14.6 13.8L12 20.4L9.4 13.8L3 11.2L9.4 8.6L12 2Z"
          stroke="white"
          strokeWidth="1.8"
          strokeLinejoin="round"
        />
        <circle cx="19" cy="5" r="1.5" fill="#67e8f9" />
        <circle cx="5" cy="18" r="1.5" fill="#a5b4fc" />
      </svg>
    </Box>
  );
}

export function AiHeroIllustration() {
  return (
    <svg width="100%" height="140" viewBox="0 0 360 140" fill="none" xmlns="http://www.w3.org/2000/svg">
      <defs>
        <linearGradient id="aiOrb" x1="0" y1="0" x2="1" y2="1">
          <stop offset="0%" stopColor="#6366f1" />
          <stop offset="100%" stopColor="#06b6d4" />
        </linearGradient>
      </defs>
      <circle cx="180" cy="70" r="46" stroke="url(#aiOrb)" strokeWidth="1.5" strokeDasharray="5 4" opacity="0.7" />
      <circle cx="180" cy="70" r="28" fill="url(#aiOrb)" opacity="0.22" />
      <path d="M180 46L186 64L204 70L186 76L180 94L174 76L156 70L174 64L180 46Z" fill="url(#aiOrb)" />
      <line x1="60" y1="40" x2="136" y2="62" stroke="#6366f1" strokeWidth="1.2" opacity="0.5" />
      <line x1="60" y1="102" x2="136" y2="78" stroke="#06b6d4" strokeWidth="1.2" opacity="0.5" />
      <line x1="300" y1="40" x2="224" y2="62" stroke="#06b6d4" strokeWidth="1.2" opacity="0.5" />
      <line x1="300" y1="102" x2="224" y2="78" stroke="#6366f1" strokeWidth="1.2" opacity="0.5" />
      <circle cx="60" cy="40" r="6" fill="#6366f1" />
      <circle cx="60" cy="102" r="6" fill="#06b6d4" />
      <circle cx="300" cy="40" r="6" fill="#06b6d4" />
      <circle cx="300" cy="102" r="6" fill="#6366f1" />
    </svg>
  );
}