<script setup>
import { toggleVote } from '@/voting.js'

defineProps({
  idea: { type: Object, required: true },
})
</script>

<template>
  <button
    type="button"
    class="w-16 rounded-lg py-2 font-bold"
    :class="[idea.voted ? 'bg-teal-700 text-white' : 'bg-slate-200 text-slate-800', idea.can.vote ? 'cursor-pointer' : 'opacity-70']"
    :disabled="!idea.can.vote"
    :aria-pressed="idea.voted"
    :aria-label="`${idea.votes} szavazat`"
    @click="toggleVote(idea.id)"
  >
    ▲ {{ idea.votes }}
  </button>
</template>
