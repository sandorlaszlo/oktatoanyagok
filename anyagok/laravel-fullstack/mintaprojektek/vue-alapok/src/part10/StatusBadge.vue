<script setup>
import { computed } from 'vue'

const props = defineProps({
  status: { type: String, required: true },
})

const styles = {
  new: ['beérkezett', 'bg-slate-200 text-slate-700'],
  reviewing: ['vizsgáljuk', 'bg-amber-100 text-amber-800'],
  planned: ['tervezzük', 'bg-sky-100 text-sky-800'],
  done: ['elkészült', 'bg-emerald-100 text-emerald-800'],
  rejected: ['elutasítva', 'bg-rose-100 text-rose-800'],
}

const label = computed(() => styles[props.status][0])
const color = computed(() => styles[props.status][1])
</script>

<template>
  <span class="rounded-full px-3 py-1 text-sm font-medium" :class="color">{{ label }}</span>
</template>
