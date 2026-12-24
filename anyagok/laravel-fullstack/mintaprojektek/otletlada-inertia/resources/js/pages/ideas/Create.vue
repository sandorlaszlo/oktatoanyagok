<script setup>
import { Head } from '@inertiajs/vue3'
import BaseCard from '@/components/BaseCard.vue'
import IdeaForm from '@/components/IdeaForm.vue'

defineProps({
  categories: { type: Array, required: true },
})
</script>

<template>
  <Head title="Új ötlet" />

  <h1 class="mb-6 text-2xl font-bold">Új ötlet</h1>
  <BaseCard>
    <IdeaForm :categories="categories" />
  </BaseCard>
</template>
