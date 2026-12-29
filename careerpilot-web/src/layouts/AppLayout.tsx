import { useState } from 'react';
import {
  AppBar,
  Box,
  Button,
  Divider,
  Drawer,
  IconButton,
  List,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  Toolbar,
  Tooltip,
  Typography,
} from '@mui/material';
import MenuIcon from '@mui/icons-material/Menu';
import LightModeIcon from '@mui/icons-material/LightMode';
import DarkModeIcon from '@mui/icons-material/DarkMode';
import DashboardIcon from '@mui/icons-material/Dashboard';
import PersonIcon from '@mui/icons-material/Person';
import DescriptionIcon from '@mui/icons-material/Description';
import WorkIcon from '@mui/icons-material/Work';
import AssignmentTurnedInIcon from '@mui/icons-material/AssignmentTurnedIn';
import BusinessIcon from '@mui/icons-material/Business';
import QuizIcon from '@mui/icons-material/Quiz';
import CalendarMonthIcon from '@mui/icons-material/CalendarMonth';
import RecordVoiceOverIcon from '@mui/icons-material/RecordVoiceOver';
import MonitorHeartIcon from '@mui/icons-material/MonitorHeart';
import LogoutIcon from '@mui/icons-material/Logout';
import { Outlet, useLocation, useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';
import { useThemeStore } from '../store/themeStore';
import { authApi } from '../api/authApi';
import { AiNeuralLogo } from '../components/AiVisuals';

const DRAWER_WIDTH = 250;

const navItems = [
  { label: 'Dashboard', path: '/', icon: <DashboardIcon /> },
  { label: 'Profile', path: '/profile', icon: <PersonIcon /> },
  { label: 'Resumes', path: '/resumes', icon: <DescriptionIcon /> },
  { label: 'Jobs & Match', path: '/jobs', icon: <WorkIcon /> },
  { label: 'Applications', path: '/applications', icon: <AssignmentTurnedInIcon /> },
  { label: 'Company Research', path: '/company-research', icon: <BusinessIcon /> },
  { label: 'Interview Prep', path: '/interview-prep', icon: <QuizIcon /> },
  { label: 'Study Planner', path: '/study-planner', icon: <CalendarMonthIcon /> },
  { label: 'Mock Interview', path: '/mock-interview', icon: <RecordVoiceOverIcon /> },
  { label: 'System Status', path: '/system-status', icon: <MonitorHeartIcon /> },
];

export function AppLayout() {
  const [mobileOpen, setMobileOpen] = useState(false);
  const location = useLocation();
  const navigate = useNavigate();
  const { user, refreshToken, clearAuth } = useAuthStore();
  const { mode, toggleMode } = useThemeStore();

  const handleLogout = async () => {
    try {
      await authApi.logout(refreshToken);
    } finally {
      clearAuth();
      navigate('/login');
    }
  };

  const drawerContent = (
    <Box
      className="flex h-full flex-col"
      sx={{
        background: 'linear-gradient(180deg, #050816 0%, #0f1631 60%, #0b1026 100%)',
        color: '#e2e8f0',
        borderRight: '1px solid rgba(148, 163, 184, 0.14)',
      }}
    >
      <Toolbar className="gap-2.5">
        <AiNeuralLogo size={34} />
        <Box>
          <Typography variant="subtitle1" sx={{ fontWeight: 800, color: '#ffffff', lineHeight: 1.6 }}>
            CareerPilot AI
          </Typography>
        </Box>
      </Toolbar>
      <Divider sx={{ borderColor: 'rgba(148, 163, 184, 0.14)' }} />
      <List className="flex-1 px-2.5 py-2">
        {navItems.map((item) => {
          const active = location.pathname === item.path;
          return (
            <ListItemButton
              key={item.path}
              selected={active}
              onClick={() => {
                navigate(item.path);
                setMobileOpen(false);
              }}
              sx={{
                borderRadius: 2,
                mb: 0.5,
                color: active ? '#ffffff' : '#cbd5e1',
                background: active
                  ? 'linear-gradient(135deg, rgba(99,102,241,0.92) 0%, rgba(6,182,212,0.82) 100%)'
                  : 'transparent',
                '&:hover': {
                  bgcolor: active ? undefined : 'rgba(255,255,255,0.08)',
                },
              }}
            >
              <ListItemIcon sx={{ minWidth: 36, color: active ? '#ffffff' : '#94a3b8' }}>{item.icon}</ListItemIcon>
              <ListItemText primary={item.label} />
            </ListItemButton>
          );
        })}
      </List>
      <Divider sx={{ borderColor: 'rgba(148, 163, 184, 0.14)' }} />
      <Box className="p-3.5">
        <Typography variant="body2" sx={{ fontWeight: 600, color: '#ffffff' }} noWrap>
          {user?.fullName}
        </Typography>
        <Typography variant="caption" noWrap sx={{ display: 'block', mb: 1.5, color: '#94a3b8' }}>
          {user?.email}
        </Typography>
        <Button
          fullWidth
          variant="outlined"
          size="small"
          startIcon={<LogoutIcon />}
          onClick={handleLogout}
          sx={{ color: '#e2e8f0', borderColor: 'rgba(148,163,184,0.35)' }}
        >
          Sign Out
        </Button>
      </Box>
    </Box>
  );

  return (
    <Box
      className="flex min-h-screen"
      sx={{
        background: mode === 'dark' ? 'var(--cp-astra-space)' : '#f4f6fb',
      }}
    >
      <AppBar
        position="fixed"
        elevation={0}
        sx={{
          width: { md: `calc(100% - ${DRAWER_WIDTH}px)` },
          ml: { md: `${DRAWER_WIDTH}px` },
          bgcolor: mode === 'dark' ? 'rgba(9, 13, 28, 0.85)' : '#ffffff',
          backdropFilter: 'blur(10px)',
          color: 'text.primary',
          borderBottom: '1px solid',
          borderColor: 'divider',
        }}
      >
        <Toolbar className="justify-between">
          <Box className="flex items-center">
            <IconButton edge="start" onClick={() => setMobileOpen(!mobileOpen)} sx={{ mr: 2, display: { md: 'none' } }}>
              <MenuIcon />
            </IconButton>
            <Typography variant="subtitle1" sx={{ fontWeight: 700 }}>
              {navItems.find((n) => n.path === location.pathname)?.label ?? 'CareerPilot AI'}
            </Typography>
          </Box>
          <Tooltip title={mode === 'dark' ? 'Switch to Light Mode' : 'Switch to Astra Dark Mode'}>
            <IconButton onClick={toggleMode} color="inherit" size="small">
              {mode === 'dark' ? <LightModeIcon fontSize="small" /> : <DarkModeIcon fontSize="small" />}
            </IconButton>
          </Tooltip>
        </Toolbar>
      </AppBar>

      <Box component="nav" sx={{ width: { md: DRAWER_WIDTH }, flexShrink: { md: 0 } }}>
        <Drawer
          variant="temporary"
          open={mobileOpen}
          onClose={() => setMobileOpen(false)}
          sx={{ display: { xs: 'block', md: 'none' }, '& .MuiDrawer-paper': { width: DRAWER_WIDTH, border: 'none' } }}
        >
          {drawerContent}
        </Drawer>
        <Drawer
          variant="permanent"
          open
          sx={{ display: { xs: 'none', md: 'block' }, '& .MuiDrawer-paper': { width: DRAWER_WIDTH, border: 'none' } }}
        >
          {drawerContent}
        </Drawer>
      </Box>

      <Box component="main" sx={{ flexGrow: 1, p: 3, mt: 8, width: { md: `calc(100% - ${DRAWER_WIDTH}px)` } }}>
        <Outlet />
      </Box>
    </Box>
  );
}