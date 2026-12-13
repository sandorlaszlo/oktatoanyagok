import { oldal } from '../site.config';

// Belső link a base útvonallal együtt (GitHub Pages alatt pl. /oktatoanyagok/...).
export function url(utvonal = ''): string {
  const base = import.meta.env.BASE_URL.replace(/\/$/, '');
  const p = utvonal.replace(/^\//, '');
  return `${base}/${p}`;
}

// Link a GitHub-repó egy mappájára vagy fájljára.
export function githubLink(utvonal: string, mappa = true): string {
  return `${oldal.github}/${mappa ? 'tree' : 'blob'}/${oldal.ag}/${utvonal.replace(/^\//, '')}`;
}
