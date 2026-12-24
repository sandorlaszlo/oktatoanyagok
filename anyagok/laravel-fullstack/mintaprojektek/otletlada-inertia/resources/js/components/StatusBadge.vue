<script setup>
import { statuses } from '@/statuses.js'

defineProps({
  status: { type: String, required: true },
})
</script>

<template>
  <span class="rounded-full px-3 py-1 text-sm font-medium" :class="statuses[status].color">{{ statuses[status].label }}</span>
</template>
