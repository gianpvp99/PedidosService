import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const backend = {
  target: 'https://localhost:7269',
  changeOrigin: true,
  secure: false
}

export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/auth': backend,
      '/api': backend
    }
  }
})