<script setup>
import { Link } from '@inertiajs/vue3'
import BaseCard from '@/components/BaseCard.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import VoteButton from '@/components/VoteButton.vue'

defineProps({
  idea: { type: Object, required: true },
})
</script>

<template>
  <BaseCard class="flex items-start gap-5">
    <VoteButton :idea="idea" class="shrink-0" />

    <div class="grow">
      <div class="flex flex-wrap items-center justify-between gap-2">
        <h2 class="text-lg font-semibold">
          <Link :href="`/ideas/${idea.id}`" class="hover:underline">{{ idea.title }}</Link>
        </h2>
        <StatusBadge :status="idea.status" />
      </div>
      <p class="mt-1 text-slate-600">{{ idea.body }}</p>
      <p class="mt-2 text-sm text-slate-500">{{ idea.category }} · {{ idea.user }} · {{ idea.comments_count }} hozzászólás</p>
    </div>
  </BaseCard>
</template>
