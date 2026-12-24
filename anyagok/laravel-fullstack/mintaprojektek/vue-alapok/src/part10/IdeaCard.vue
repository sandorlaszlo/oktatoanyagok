<script setup>
import BaseCard from './BaseCard.vue'
import StatusBadge from './StatusBadge.vue'
import VoteButton from './VoteButton.vue'

defineProps({
  idea: { type: Object, required: true },
})

defineEmits(['vote'])
</script>

<template>
  <BaseCard class="flex items-start gap-5">
    <VoteButton :votes="idea.votes" :voted="idea.voted" class="shrink-0" @toggle="$emit('vote', idea.id)" />

    <div class="grow">
      <div class="flex flex-wrap items-center justify-between gap-2">
        <h2 class="text-lg font-semibold">{{ idea.title }}</h2>
        <StatusBadge :status="idea.status" />
      </div>
      <p class="mt-1 text-slate-600">{{ idea.body }}</p>
      <p class="mt-2 text-sm text-slate-500">{{ idea.category }} · {{ idea.user }} · {{ idea.comments }} hozzászólás</p>
    </div>
  </BaseCard>
</template>
