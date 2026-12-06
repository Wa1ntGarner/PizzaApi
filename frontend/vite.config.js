import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// Прокси для /api: запросы фронтенда уходят на ASP.NET Core API.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5297',
        changeOrigin: true,
      },
      '/uploads': {
        target: 'http://localhost:5297',
        changeOrigin: true,
      },
    },
  },
});
