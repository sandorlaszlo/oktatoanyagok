<script setup>
import { reactive, watch } from 'vue'
import { Deferred, Head, router } from '@inertiajs/vue3'
import BaseCard from '@/components/BaseCard.vue'
import FilterBar from '@/components/FilterBar.vue'
import IdeaCard from '@/components/IdeaCard.vue'
import PageLinks from '@/components/PageLinks.vue'
import StatusBadge from '@/components/StatusBadge.vue'

const props = defineProps({
  ideas: { type: Object, required: true }, // data, links, meta
  filters: { type: Object, required: true },
  categories: { type: Array, required: true },
  stats: { type: Object, default: null }, // késve érkezik
})

// A szűrők másolata: ezt írják a mezők, a propot nem módosítjuk
const filters = reactive({ ...props.filters })

// Gépelés közben 300 ezredmásodpercet várunk, hogy ne minden betűnél menjen kérés
let timer
watch(filters, () => {
  clearTimeout(timer)
  timer = setTimeout(search, 300)
})

function search() {
  // Az üres szűrők ne kerüljenek a címsorba
  const query = Object.fromEntries(Object.entries(filters).filter(([, value]) => value !== ''))

  router.get('/ideas', query, {
    only: ['ideas', 'filters'],
    preserveState: true,
    preserveScroll: true,
    replace: true,
  })
}
</script>

<template>
  <Head title="Ötletek" />

  <h1 class="text-2xl font-bold">Ötletek</h1>
  <p class="text-slate-500">{{ ideas.meta.total }} találat</p>

  <Deferred data="stats">
    <template #fallback>
      <p class="mt-3 text-slate-500">Összesítés betöltése…</p>
    </template>
    <p class="mt-3 flex flex-wrap gap-x-4 gap-y-2">
      <span v-for="(total, status) in stats" :key="status"><StatusBadge :status="status" /> {{ total }}</span>
    </p>
  </Deferred>

  <FilterBar
    v-model:q="filters.q"
    v-model:category="filters.category"
    v-model:status="filters.status"
    v-model:sort="filters.sort"
    :categories="categories"
    class="mt-6"
  />

  <div class="mt-6 space-y-4">
    <IdeaCard v-for="idea in ideas.data" :key="idea.id" :idea="idea" />
    <BaseCard v-if="ideas.data.length === 0">Nincs a feltételeknek megfelelő ötlet.</BaseCard>
  </div>

  <PageLinks :links="ideas.links" :meta="ideas.meta" />
</template>
