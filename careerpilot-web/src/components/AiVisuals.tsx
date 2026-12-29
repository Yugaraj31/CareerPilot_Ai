import { Box } from '@mui/material';

export function AiNeuralLogo({ size = 36 }: { size?: number }) {
  return (
    <Box
      sx={{
        width: size,
        height: size,
        borderRadius: 2.5,
        background: 'linear-gradient(135deg, #6366f1 0%, #8b5cf6 50%, #06b6d4 100%)',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        flexShrink: 0,
        boxShadow: '0 4px 16px rgba(99, 102, 241, 0.45)',
      }}
    >
      <svg width={size * 0.6} height={size * 0.6} viewBox="0 0 24 24" fill="none">
        <path
          d="M12 2L14.6 8.6L21 11.2L14.6 13.8L12 20.4L9.4 13.8L3 11.2L9.4 8.6L12 2Z"
          stroke="white"
          strokeWidth="1.8"
          strokeLinejoin="round"
        />
        <circle cx="19" cy="5" r="1.5" fill="#67e8f9" />
      </svg>
    </Box>
  );
}

export function AstraSpaceOrb() {
  return (
    <svg width="100%" height="170" viewBox="0 0 320 170" fill="none" xmlns="http://www.w3.org/2000/svg">
      <defs>
        <radialGradient id="astraCore" cx="38%" cy="35%" r="65%">
          <stop offset="0%" stopColor="#f0abfc" />
          <stop offset="38%" stopColor="#818cf8" />
          <stop offset="75%" stopColor="#06b6d4" />
          <stop offset="100%" stopColor="#1e1b4b" />
        </radialGradient>
        <radialGradient id="astraGlow" cx="50%" cy="50%" r="50%">
          <stop offset="0%" stopColor="#8b5cf6" stopOpacity="0.55" />
          <stop offset="100%" stopColor="#050816" stopOpacity="0" />
        </radialGradient>
      </defs>
      <circle cx="160" cy="85" r="78" fill="url(#astraGlow)" />
      <ellipse cx="160" cy="85" rx="70" ry="26" transform="rotate(-18 160 85)" stroke="#67e8f9" strokeOpacity="0.45" strokeWidth="1.3" />
      <ellipse cx="160" cy="85" rx="64" ry="22" transform="rotate(24 160 85)" stroke="#a78bfa" strokeOpacity="0.4" strokeWidth="1.2" strokeDasharray="4 4" />
      <circle cx="160" cy="85" r="40" fill="url(#astraCore)" />
      <circle cx="145" cy="70" r="11" fill="#ffffff" fillOpacity="0.32" />
      <circle cx="52" cy="42" r="2.5" fill="#67e8f9" />
      <circle cx="268" cy="48" r="2" fill="#c4b5fd" />
      <circle cx="256" cy="128" r="3" fill="#38bdf8" />
      <circle cx="72" cy="132" r="2" fill="#f0abfc" />
    </svg>
  );
}