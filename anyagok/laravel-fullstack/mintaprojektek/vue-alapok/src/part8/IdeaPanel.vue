<script setup>
import { computed, ref } from 'vue'

// 8. rész: egyetlen komponens, saját állapottal

const title = 'Fedett biciklitároló'
const body =
  'A mostani tárolóba kevés kerékpár fér, és esőben minden elázik. Egy fedett, zárható tároló sokat segítene a bringával járóknak.'

const votes = ref(11)
const voted = ref(false)
const open = ref(false)

const popular = computed(() => votes.value >= 12)
const shortBody = computed(() => (open.value ? body : body.slice(0, 60) + '…'))

function toggleVote() {
  votes.value += voted.value ? -1 : 1
  voted.value = !voted.value
}
</script>

<template>
  <article class="rounded-xl bg-white p-5 shadow-sm" :class="{ 'ring-2 ring-teal-600': voted }">
    <h1 class="text-xl font-bold">{{ title }}</h1>
    <p class="mt-2 text-slate-600">{{ shortBody }}</p>

    <button type="button" class="mt-1 cursor-pointer text-teal-700 hover:underline" @click="open = !open">
      {{ open ? 'Kevesebb' : 'Tovább' }}
    </button>

    <div class="mt-4 flex items-center gap-4">
      <button
        type="button"
        class="cursor-pointer rounded-lg px-4 py-2 font-medium"
        :class="voted ? 'bg-slate-200 text-slate-800' : 'bg-teal-700 text-white'"
        @click="toggleVote"
      >
        {{ voted ? 'Visszavonom' : 'Szavazok' }}
      </button>
      <span>{{ votes }} szavazat{{ popular ? ' · népszerű' : '' }}</span>
    </div>
  </article>
</template>
