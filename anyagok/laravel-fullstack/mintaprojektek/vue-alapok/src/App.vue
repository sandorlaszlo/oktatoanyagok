<script setup>
import { ref } from 'vue'
import IdeaPanel from './part8/IdeaPanel.vue'
import IdeaList from './part9/IdeaList.vue'
import IdeaBoard from './part10/IdeaBoard.vue'

// Melyik rész látszik? A címsor végén lévő # után is megadható: /#9
const parts = { 8: 'Első komponens', 9: 'Lista és szűrő', 10: 'Komponensek' }
const current = ref(location.hash.slice(1) in parts ? location.hash.slice(1) : '8')
</script>

<template>
  <header class="border-b border-slate-200 bg-white">
    <nav class="mx-auto flex max-w-3xl flex-wrap items-center gap-6 px-4 py-3">
      <strong class="text-lg text-teal-700">Ötletláda</strong>
      <a
        v-for="(title, part) in parts"
        :key="part"
        :href="'#' + part"
        class="py-1"
        :class="part === current ? 'border-b-2 border-teal-700 font-semibold' : 'text-slate-500'"
        @click="current = part"
      >
        {{ part }}. {{ title }}
      </a>
    </nav>
  </header>

  <main class="mx-auto max-w-3xl px-4 py-8">
    <IdeaPanel v-if="current === '8'" />
    <IdeaList v-else-if="current === '9'" />
    <IdeaBoard v-else />
  </main>
</template>
