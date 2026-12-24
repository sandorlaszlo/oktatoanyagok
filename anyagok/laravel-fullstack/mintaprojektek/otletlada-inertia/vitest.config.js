import { fileURLToPath } from 'node:url';
import vue from '@vitejs/plugin-vue';
import { defineConfig } from 'vitest/config';

// A komponenstesztekhez nem kell Laravel, ezért külön, rövid beállítás van
export default defineConfig({
    plugins: [vue()],
    resolve: {
        alias: { '@': fileURLToPath(new URL('./resources/js', import.meta.url)) },
    },
    test: {
        environment: 'happy-dom', // böngésző helyett egy egyszerű DOM a memóriában
        include: ['tests/js/**/*.test.js'],
    },
});
