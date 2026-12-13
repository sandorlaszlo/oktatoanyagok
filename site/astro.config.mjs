// @ts-check
import { defineConfig } from 'astro/config';

// SITE_URL és SITE_BASE a közzétételkor állítható (pl. GitHub Pages alatt SITE_BASE=/oktatoanyagok).
export default defineConfig({
  site: process.env.SITE_URL || 'https://example.com',
  base: process.env.SITE_BASE || '/',
  trailingSlash: 'always',
  build: { format: 'directory' },
  devToolbar: { enabled: false },
});
