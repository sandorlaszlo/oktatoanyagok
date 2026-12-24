<script setup>
defineProps({
  votes: { type: Number, required: true },
  voted: { type: Boolean, default: false },
})

const emit = defineEmits(['toggle'])
</script>

<template>
  <button
    type="button"
    class="w-16 cursor-pointer rounded-lg py-2 font-bold"
    :class="voted ? 'bg-teal-700 text-white' : 'bg-slate-200 text-slate-800'"
    :aria-pressed="voted"
    @click="emit('toggle')"
  >
    ▲ {{ votes }}
  </button>
</template>
