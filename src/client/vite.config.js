import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';
// vite.config.ts ile aynı tutulmalıdır: Vite önce bu dosyayı okur.
export default defineConfig(({ mode }) => {
    const apiTarget = mode === 'local-api' ? 'http://localhost:8090' : 'http://localhost:8080';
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
    };
});
