import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  test: {
    environment: 'jsdom',
    globals: true,
    setupFiles: ['./src/test/setup.js'],
    // Les dates sont vérifiées pour une machine en UTC (cas le plus défavorable du bogue de fuseau).
    env: { TZ: 'UTC' },
  },
})
