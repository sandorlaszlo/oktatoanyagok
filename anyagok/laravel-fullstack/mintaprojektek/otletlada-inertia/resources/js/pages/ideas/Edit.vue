<script setup>
import { Head } from '@inertiajs/vue3'
import BaseCard from '@/components/BaseCard.vue'
import IdeaForm from '@/components/IdeaForm.vue'

defineProps({
  idea: { type: Object, required: true },
  categories: { type: Array, required: true },
})
</script>

<template>
  <Head title="Ötlet módosítása" />

  <h1 class="mb-6 text-2xl font-bold">Ötlet módosítása</h1>
  <BaseCard>
    <IdeaForm :categories="categories" :idea="idea" />
  </BaseCard>
</template>
