import { AppBar, Box, Toolbar, Typography } from '@mui/material';
import { Route, Routes } from 'react-router-dom';
import { SystemStatusPage } from './features/dashboard/SystemStatusPage';

export function App() {
  return (
    <Box className="min-h-screen bg-slate-50">
      <AppBar position="static" elevation={0}>
        <Toolbar>
          <Typography variant="h6" sx={{ fontWeight: 700 }}>
            CareerPilot AI
          </Typography>
        </Toolbar>
      </AppBar>
      <Routes>
        <Route path="/" element={<SystemStatusPage />} />
      </Routes>
    </Box>
  );
}

export default App;