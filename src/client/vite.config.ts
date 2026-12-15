import { defineConfig } from 'vitest/config'
import react from '@vitejs/plugin-react'

// API varsayılan olarak 8080'dedir. 8080 Docker'daki API tarafından kullanılıyorsa
// `--mode local-api` ile 8090'daki yerel API'ye bağlanılır (bkz. .claude/launch.json).
export default defineConfig(({ mode }) => {
  const apiTarget = mode === 'local-api' ? 'http://localhost:8090' : 'http://localhost:8080'
  return {
    plugins: [react()],
    server: {
      port: 5173,
      proxy: {
        '/api': apiTarget,
        '/health': apiTarget,
      },
    },
    test: {
      environment: 'jsdom',
      setupFiles: './src/test/setup.ts',
    },
  }
})
