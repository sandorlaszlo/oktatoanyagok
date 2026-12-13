// Az anyagok/ mappa beolvasása. Minden adat a kurzus.yml és info.yml fájlokból,
// valamint a jegyzet.html fájlokból jön, kézzel vezetett lista nincs.
import fs from 'node:fs';
import path from 'node:path';
import { execFileSync } from 'node:child_process';
import { parse } from 'yaml';

export const ANYAGOK = path.resolve(process.cwd(), '..', 'anyagok');

export interface Resz {
  kurzus: string;
  slug: string;
  cim: string;
  sorszam: number;
  leiras: string;
  mintaprojekt?: string;
  frissitve: Date;
  fajl: string;
}

export interface Mintaprojekt {
  kurzus: string;
  slug: string;
  cim: string;
  leiras: string;
  readme: string;
  reszek: number[];
}

export interface Kurzus {
  slug: string;
  cim: string;
  leiras: string;
  technologiak: string[];
  sorrend: number;
  szin: string;
  reszek: Resz[];
  mintaprojektek: Mintaprojekt[];
  frissitve: Date;
}

const olvas = (f: string) => fs.readFileSync(f, 'utf-8');

function utolsoModositas(fajl: string): Date {
  try {
    const ki = execFileSync('git', ['log', '-1', '--format=%cI', '--', fajl], {
      cwd: ANYAGOK,
      encoding: 'utf-8',
    }).trim();
    if (ki) return new Date(ki);
  } catch {
    /* nincs git: marad a fájl dátuma */
  }
  return fs.statSync(fajl).mtime;
}

// A jegyzet rövid leírása: a bevezető (<p class="lead">) első mondata,
// ennek hiányában a <meta name="description"> vagy <meta name="claude:search">.
function jegyzetLeiras(html: string): string {
  const elsoMondat = (s: string) => s.split(/(?<=[.!?])\s+(?=[A-ZÁÉÍÓÖŐÚÜŰ„])/)[0].trim();
  const lead = html.match(/<p class="lead">([\s\S]*?)<\/p>/i);
  if (lead) {
    const szoveg = lead[1].replace(/<[^>]+>/g, '').replace(/&nbsp;/g, ' ').replace(/\s+/g, ' ');
    return elsoMondat(szoveg);
  }
  const m =
    html.match(/<meta\s+name="description"\s+content="([^"]*)"/i) ??
    html.match(/<meta\s+name="claude:search"\s+content="([^"]*)"/i);
  if (!m) return '';
  const s = elsoMondat(m[1].replace(/^.*?\d+\.\s*rész:\s*/i, ''));
  return s.charAt(0).toUpperCase() + s.slice(1);
}

function readmeAdatok(md: string, slug: string) {
  const cim = md.match(/^#\s+(.+)$/m)?.[1].trim() ?? slug;
  const bekezdes = md
    .replace(/^#.*$/gm, '')
    .split(/\n\s*\n/)
    .map((b) => b.trim())
    .find((b) => b && !b.startsWith('|') && !b.startsWith('```') && !b.startsWith('-'));
  return { cim, leiras: (bekezdes ?? '').replace(/\s*\n\s*/g, ' ').replace(/:$/, '.') };
}

let gyorsitotar: Kurzus[] | null = null;

export function kurzusok(): Kurzus[] {
  if (gyorsitotar) return gyorsitotar;
  const lista: Kurzus[] = [];

  for (const k of fs.readdirSync(ANYAGOK)) {
    const kd = path.join(ANYAGOK, k);
    const yml = path.join(kd, 'kurzus.yml');
    if (!fs.existsSync(yml)) continue;
    const ka = parse(olvas(yml));

    const reszek: Resz[] = fs
      .readdirSync(kd)
      .filter((r) => fs.existsSync(path.join(kd, r, 'info.yml')))
      .map((r) => {
        const ia = parse(olvas(path.join(kd, r, 'info.yml')));
        const fajl = path.join(kd, r, 'jegyzet.html');
        return {
          kurzus: k,
          slug: r,
          cim: String(ia.cim),
          sorszam: Number(ia.sorszam),
          leiras: ia.leiras ?? jegyzetLeiras(olvas(fajl)),
          mintaprojekt: ia.mintaprojekt,
          frissitve: utolsoModositas(fajl),
          fajl,
        };
      })
      .sort((a, b) => a.sorszam - b.sorszam);

    const md = path.join(kd, 'mintaprojektek');
    const mintaprojektek: Mintaprojekt[] = fs.existsSync(md)
      ? fs
          .readdirSync(md)
          .filter((p) => fs.statSync(path.join(md, p)).isDirectory())
          .map((p) => {
            const rf = path.join(md, p, 'README.md');
            const readme = fs.existsSync(rf) ? olvas(rf) : '';
            return {
              kurzus: k,
              slug: p,
              ...readmeAdatok(readme, p),
              readme,
              reszek: reszek.filter((r) => r.mintaprojekt === p).map((r) => r.sorszam),
            };
          })
          .sort((a, b) => (a.reszek[0] ?? 99) - (b.reszek[0] ?? 99))
      : [];

    lista.push({
      slug: k,
      cim: String(ka.cim),
      leiras: String(ka.leiras ?? ''),
      technologiak: ka.technologiak ?? [],
      sorrend: Number(ka.sorrend ?? 99),
      szin: ka.szin ?? '#0b6e8a',
      reszek,
      mintaprojektek,
      frissitve: new Date(Math.max(...reszek.map((r) => r.frissitve.getTime()))),
    });
  }

  gyorsitotar = lista.sort((a, b) => a.sorrend - b.sorrend);
  return gyorsitotar;
}

export const kurzus = (slug: string) => kurzusok().find((k) => k.slug === slug)!;

export const osszesResz = () => kurzusok().flatMap((k) => k.reszek);

export const datum = (d: Date) =>
  d.toLocaleDateString('hu-HU', { year: 'numeric', month: 'long', day: 'numeric' });

export const tartomany = (szamok: number[]) =>
  szamok.length === 0
    ? ''
    : szamok.length === 1
      ? `${szamok[0]}. rész`
      : `${szamok[0]}–${szamok[szamok.length - 1]}. rész`;
