<script setup>
import { ref } from 'vue'
import { router } from '@inertiajs/vue3'
import BaseButton from '@/components/BaseButton.vue'

const props = defineProps({
  url: { type: String, required: true },
})

const sure = ref(false)
</script>

<template>
  <BaseButton v-if="!sure" type="button" variant="danger" @click="sure = true">Törlés</BaseButton>
  <div v-else class="flex items-center gap-3">
    <span>Biztosan törlöd?</span>
    <BaseButton type="button" variant="danger" @click="router.delete(props.url)">Igen</BaseButton>
    <BaseButton type="button" variant="secondary" @click="sure = false">Mégse</BaseButton>
  </div>
</template>
