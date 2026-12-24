<script setup>
import { computed } from 'vue'
import { Head, Link, router, usePage } from '@inertiajs/vue3'
import BaseCard from '@/components/BaseCard.vue'
import CommentForm from '@/components/CommentForm.vue'
import DeleteButton from '@/components/DeleteButton.vue'
import StatusBadge from '@/components/StatusBadge.vue'
import VoteButton from '@/components/VoteButton.vue'
import { statuses } from '@/statuses.js'

const props = defineProps({
  idea: { type: Object, required: true },
})

const page = usePage()
const user = computed(() => page.props.auth.user)

function changeStatus(status) {
  router.patch(`/ideas/${props.idea.id}/status`, { status }, { preserveScroll: true })
}
</script>

<template>
  <Head :title="idea.title" />

  <Link href="/ideas" class="text-teal-700 hover:underline">← Vissza a listához</Link>

  <BaseCard class="mt-4">
    <div class="flex items-start justify-between gap-4">
      <h1 class="text-2xl font-bold">{{ idea.title }}</h1>
      <StatusBadge :status="idea.status" class="shrink-0" />
    </div>
    <p class="mt-1 text-sm text-slate-500">{{ idea.category }} · {{ idea.user }} · {{ idea.created }}</p>
    <p class="mt-4">{{ idea.body }}</p>

    <div class="mt-4 flex flex-wrap items-center gap-4 border-t border-slate-200 pt-4">
      <VoteButton :idea="idea" />
      <Link v-if="!user" href="/login" class="text-teal-700 hover:underline">A szavazáshoz lépj be</Link>

      <Link v-if="idea.can.update" :href="`/ideas/${idea.id}/edit`" class="text-teal-700 hover:underline">Módosítás</Link>
      <DeleteButton v-if="idea.can.delete" :url="`/ideas/${idea.id}`" />
    </div>

    <label v-if="idea.can.changeStatus" class="mt-4 flex items-center gap-3">
      Állapot:
      <select :value="idea.status" class="input w-auto" @change="changeStatus($event.target.value)">
        <option v-for="(status, value) in statuses" :key="value" :value="value">{{ status.label }}</option>
      </select>
    </label>
  </BaseCard>

  <h2 class="mt-8 mb-3 text-xl font-bold">Hozzászólások</h2>

  <div class="space-y-3">
    <BaseCard v-for="comment in idea.comments" :key="comment.id">
      <p>{{ comment.body }}</p>
      <p class="mt-1 text-sm text-slate-500">{{ comment.user }}, {{ comment.created }}</p>
    </BaseCard>
    <p v-if="idea.comments.length === 0" class="text-slate-500">Még senki nem szólt hozzá.</p>
  </div>

  <CommentForm v-if="user" :idea-id="idea.id" />
</template>
