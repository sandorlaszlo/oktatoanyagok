<script setup>
import BasePanel from './BasePanel.vue'
import FilterBar from './FilterBar.vue'
import IdeaCard from './IdeaCard.vue'
import IdeaForm from './IdeaForm.vue'
import { useIdeas } from './useIdeas.js'

// 10. rész: az állapot itt van, a gyerekek megjelenítenek és jeleznek
const { ideas, loading, error, q, category, categories, visible, toggleVote, add } = useIdeas()
</script>

<template>
  <h1 class="text-2xl font-bold">Ötletek</h1>

  <p v-if="loading" class="mt-4 text-slate-500">Betöltés…</p>
  <p v-else-if="error" class="mt-4 text-rose-700">{{ error }}</p>

  <div v-else class="mt-1 space-y-4">
    <p class="text-slate-500">{{ visible.length }} / {{ ideas.length }} ötlet látszik</p>

    <FilterBar v-model:q="q" v-model:category="category" :categories="categories" />

    <BasePanel v-slot="{ close }" title="Új ötlet">
      <IdeaForm :categories="categories" @save="(data) => { add(data); close() }" />
    </BasePanel>

    <IdeaCard v-for="idea in visible" :key="idea.id" :idea="idea" @vote="toggleVote" />

    <p v-if="visible.length === 0" class="text-slate-500">Nincs a feltételeknek megfelelő ötlet.</p>
  </div>
</template>
