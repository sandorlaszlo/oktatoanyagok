<script setup>
defineProps({
  label: { type: String, required: true },
  name: { type: String, required: true },
  error: { type: String, default: '' },
})
</script>

<template>
  <div>
    <label :for="name" class="mb-1 block font-medium">{{ label }}</label>
    <slot />
    <p v-if="error" class="mt-1 text-sm text-rose-700">{{ error }}</p>
  </div>
</template>
