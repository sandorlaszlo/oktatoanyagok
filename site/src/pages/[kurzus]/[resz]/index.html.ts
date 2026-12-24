// A jegyzetek kiszolgálása: az eredeti HTML változatlan marad, csak egy vékony
// navigációs sáv kerül a tetejére és egy „tovább” doboz az aljára.
import fs from 'node:fs';
import type { APIRoute } from 'astro';
import { kurzusok, type Kurzus, type Resz } from '../../../lib/anyagok';
import { url } from '../../../lib/url';
import { oldal } from '../../../site.config';

export function getStaticPaths() {
  return kurzusok().flatMap((k) =>
    k.reszek.map((r, i) => ({
      params: { kurzus: k.slug, resz: r.slug },
      props: { k, r, elozo: k.reszek[i - 1], kovetkezo: k.reszek[i + 1] },
    })),
  );
}

const esc = (s: string) =>
  s.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/"/g, '&quot;');

const CSS = `
.oa-bar,.oa-foot{--oa-bg:light-dark(#ffffff,#06222e);--oa-ice:light-dark(#dff1f7,#0b3343);--oa-ink:light-dark(#06222e,#e3f2f7);--oa-mute:light-dark(#3e5a66,#9cc0cc);--oa-line:light-dark(#b9dbe6,#1d4b5c);--oa-teal:light-dark(#0b6e8a,#5cc8e6);font:15px/1.4 Inter,system-ui,sans-serif;color:var(--oa-ink)}
.oa-bar{background:var(--oa-bg);border-bottom:1px solid var(--oa-line)}
.oa-in{max-width:1120px;margin:0 auto;padding:0 max(4vw,16px);display:flex;align-items:center;gap:12px;min-height:52px}
.oa-crumbs{display:flex;align-items:center;gap:8px;flex-wrap:wrap;min-width:0}
.oa-crumbs a{color:inherit;text-decoration:none;font-weight:600}
.oa-crumbs a:hover{color:var(--oa-teal)}
.oa-crumbs .oa-sep{color:var(--oa-mute)}
.oa-home{display:flex;align-items:center;gap:8px}
.oa-home img{width:24px;height:24px;display:block}
.oa-dot{width:9px;height:9px;border-radius:50%;background:var(--oa-c);display:inline-block}
.oa-nav{margin-left:auto;display:flex;gap:4px;align-items:center;flex:none}
.oa-nav a,.oa-nav button{display:inline-flex;align-items:center;gap:6px;min-height:36px;padding:0 10px;border-radius:8px;border:1px solid transparent;background:none;color:inherit;text-decoration:none;font:600 14px Inter,system-ui,sans-serif;cursor:pointer}
.oa-nav a:hover,.oa-nav button:hover{background:var(--oa-ice)}
.oa-nav svg{width:17px;height:17px}
.oa-foot{border-top:1px solid var(--oa-line);background:var(--oa-ice);padding:36px 0 44px}
.oa-foot .oa-in{display:grid;gap:14px;grid-template-columns:repeat(auto-fit,minmax(min(100%,260px),1fr));align-items:stretch}
.oa-card{display:flex;flex-direction:column;gap:4px;padding:16px 18px;border-radius:12px;border:1px solid var(--oa-line);background:var(--oa-bg);color:inherit;text-decoration:none}
.oa-card:hover{border-color:var(--oa-c)}
.oa-card small{color:var(--oa-mute);font-size:13px;font-weight:600;text-transform:uppercase;letter-spacing:.04em}
.oa-card b{font:700 18px "Space Grotesk",Inter,sans-serif;letter-spacing:-.01em}
.oa-card.oa-next{text-align:right}
@media (max-width:640px){.oa-hide{display:none}}
@media print{.oa-bar,.oa-foot{display:none}}
`;

const ikonTema =
  '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><path d="M21 12.8A9 9 0 1 1 11.2 3a7 7 0 0 0 9.8 9.8z"/></svg>';
const ikonKereses =
  '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" aria-hidden="true"><circle cx="11" cy="11" r="7"/><path d="m20 20-3.5-3.5"/></svg>';

function sav(k: Kurzus, r: Resz, elozo?: Resz, kovetkezo?: Resz) {
  const reszUrl = (x: Resz) => url(`${k.slug}/${x.slug}/`);
  return `
<header class="oa-bar" data-pagefind-ignore style="--oa-c:${k.szin}">
  <div class="oa-in">
    <nav class="oa-crumbs" aria-label="Hol vagy">
      <a class="oa-home" href="${url()}"><img src="${url('favicon.svg')}" alt=""><span class="oa-hide">${esc(oldal.cim)}</span></a>
      <span class="oa-sep">›</span>
      <a href="${url(`${k.slug}/`)}"><span class="oa-dot"></span> ${esc(k.cim)}</a>
      <span class="oa-sep">›</span>
      <span>${r.sorszam}. rész</span>
    </nav>
    <nav class="oa-nav" aria-label="Lapozás">
      ${elozo ? `<a href="${reszUrl(elozo)}" title="${esc(elozo.cim)}">← <span class="oa-hide">Előző</span></a>` : ''}
      ${kovetkezo ? `<a href="${reszUrl(kovetkezo)}" title="${esc(kovetkezo.cim)}"><span class="oa-hide">Következő</span> →</a>` : ''}
      <a href="${url('kereses/')}" aria-label="Keresés az összes jegyzetben">${ikonKereses}</a>
      <button type="button" id="oa-tema" aria-label="Világos vagy sötét mód">${ikonTema}</button>
    </nav>
  </div>
</header>`;
}

function lab(k: Kurzus, r: Resz, elozo?: Resz, kovetkezo?: Resz) {
  const reszUrl = (x: Resz) => url(`${k.slug}/${x.slug}/`);
  const p = r.mintaprojekt && k.mintaprojektek.find((m) => m.slug === r.mintaprojekt);
  const kartyak = [
    elozo &&
      `<a class="oa-card" href="${reszUrl(elozo)}"><small>← Előző rész</small><b>${elozo.sorszam}. ${esc(elozo.cim)}</b></a>`,
    p &&
      `<a class="oa-card" href="${url(`${k.slug}/minta/${p.slug}/`)}"><small>A rész mintaprojektje</small><b>${esc(p.cim)}</b></a>`,
    kovetkezo
      ? `<a class="oa-card oa-next" href="${reszUrl(kovetkezo)}"><small>Következő rész →</small><b>${kovetkezo.sorszam}. ${esc(kovetkezo.cim)}</b></a>`
      : `<a class="oa-card oa-next" href="${url(`${k.slug}/`)}"><small>A kurzus végére értél</small><b>Vissza: ${esc(k.cim)}</b></a>`,
  ].filter(Boolean);
  return `
<footer class="oa-foot" data-pagefind-ignore style="--oa-c:${k.szin}">
  <div class="oa-in">${kartyak.join('')}</div>
</footer>
<script>
document.getElementById('oa-tema')?.addEventListener('click',()=>{const d=document.documentElement;const s=d.dataset.theme?d.dataset.theme==='dark':matchMedia('(prefers-color-scheme: dark)').matches;d.dataset.theme=s?'light':'dark';try{localStorage.setItem('oa-theme',d.dataset.theme)}catch(e){}});
</script>`;
}

export const GET: APIRoute = ({ props }) => {
  const { k, r, elozo, kovetkezo } = props as { k: Kurzus; r: Resz; elozo?: Resz; kovetkezo?: Resz };
  let html = fs.readFileSync(r.fajl, 'utf-8');

  // Hivatkozások a többi jegyzetre: ../01-valami/jegyzet.html → ../01-valami/
  // Másik kurzusra is: ../../laravel-api/03-validalas/jegyzet.html#tombok → ../../laravel-api/03-validalas/#tombok
  html = html.replace(/(["'])((?:\.\.\/)+(?:[\w-]+\/)+)jegyzet\.html/g, '$1$2');

  const fej = `
<link rel="icon" href="${url('favicon.svg')}" type="image/svg+xml">
<script>try{var t=localStorage.getItem('oa-theme');if(t)document.documentElement.dataset.theme=t}catch(e){}</script>
<style>${CSS}</style>`;
  html = html.replace(/<\/head>/i, `${fej}\n</head>`);

  const cim = `${k.cim} ${r.sorszam}. rész: ${r.cim}`;
  html = html.replace(
    /<body([^>]*)>/i,
    `<body$1 data-pagefind-body data-pagefind-filter="kurzus:${esc(k.cim)}" data-pagefind-meta="title:${esc(cim)}">${sav(k, r, elozo, kovetkezo)}`,
  );
  // Az utolsó </body> elé kerül: a szemléltetők JavaScript-kódjában is lehet </body>,
  // és ha oda szúrnánk be, a lábléc <script> eleme kettévágná a jegyzet scriptjét.
  const veg = html.toLowerCase().lastIndexOf('</body>');
  if (veg === -1) throw new Error(`Hiányzik a </body>: ${r.fajl}`);
  html = `${html.slice(0, veg)}${lab(k, r, elozo, kovetkezo)}\n${html.slice(veg)}`;

  return new Response(html, { headers: { 'Content-Type': 'text/html; charset=utf-8' } });
};
