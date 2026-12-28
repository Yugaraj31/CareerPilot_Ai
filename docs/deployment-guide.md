# Deployment Guide

- **Frontend (`careerpilot-web`):** Deploy to Cloudflare Pages or Vercel with `VITE_API_BASE_URL` pointing to the hosted API.
- **Backend (`CareerPilot.API`):** Deploy `docker/Dockerfile.api` to Render Docker Web Service (note: free instances spin down on inactivity).
- **Database:** Provision a persistent managed MySQL 8.x instance (do not rely on expiring 30-day free DB tiers for permanent data).
- **Required Production Environment Variables:**
  - `ASPNETCORE_ENVIRONMENT=Production`
  - `ConnectionStrings__DefaultConnection`
  - `Jwt__SigningKey` (min 32 characters)
  - `Cors__AllowedOrigins__0`
  - `AI__Provider=Disabled` (never point a hosted container at `http://localhost:11434`)