// Az állapotok magyar neve és színe; az értékek ugyanazok, mint az App\Enums\IdeaStatus enumban
export const statuses = {
  new: { label: 'beérkezett', color: 'bg-slate-200 text-slate-700' },
  reviewing: { label: 'vizsgáljuk', color: 'bg-amber-100 text-amber-800' },
  planned: { label: 'tervezzük', color: 'bg-sky-100 text-sky-800' },
  done: { label: 'elkészült', color: 'bg-emerald-100 text-emerald-800' },
  rejected: { label: 'elutasítva', color: 'bg-rose-100 text-rose-800' },
}
