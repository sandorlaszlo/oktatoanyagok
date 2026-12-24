<script setup>
defineProps({
  categories: { type: Array, required: true },
})

// Két v-model egy komponensen: <FilterBar v-model:q="…" v-model:category="…" />
const q = defineModel('q', { default: '' })
const category = defineModel('category', { default: '' })
</script>

<template>
  <div class="flex flex-wrap gap-3">
    <input v-model="q" type="search" placeholder="Keresés…" aria-label="Keresés" class="grow rounded-lg border border-slate-300 bg-white px-3 py-2" />

    <select v-model="category" aria-label="Kategória" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
      <option value="">minden kategória</option>
      <option v-for="name in categories" :key="name">{{ name }}</option>
    </select>
  </div>
</template>
