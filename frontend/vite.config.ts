import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// Same origin for the API, so SameSite=Strict cookies work without CORS
const backend = { target: 'http://localhost:5167', changeOrigin: false }

export default defineConfig({
  plugins: [react()],
  server: { proxy: { '/auth': backend, '/service': backend, '/signin-google': backend, '/signin-github': backend } },
})
