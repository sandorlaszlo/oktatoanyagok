<script setup>
import { ref } from 'vue'
import { Head, Link, router, usePoll } from '@inertiajs/vue3'
import { statuses } from '@/statuses.js'

const props = defineProps({
  ideas: { type: Array, required: true },
})

// Tíz másodpercenként friss adat, hogy a másik admin mozgatásai is látsszanak
usePoll(10000, { only: ['ideas'] })

const dragged = ref(null) // az éppen húzott ötlet azonosítója
const over = ref(null) // az oszlop, amely fölött jár

function inColumn(status) {
  return props.ideas.filter((idea) => idea.status === status)
}

function move(id, status) {
  over.value = null
  if (props.ideas.find((idea) => idea.id === id)?.status === status) return

  router
    .optimistic((props) => ({
      ideas: props.ideas.map((idea) => (idea.id === id ? { ...idea, status } : idea)),
    }))
    .patch(`/ideas/${id}/status`, { status }, { only: ['ideas'], preserveScroll: true })
}
</script>

<template>
  <Head title="Tábla" />

  <h1 class="text-2xl font-bold">Tábla</h1>
  <p class="text-slate-500">Húzd át az ötletet a másik oszlopba, vagy válassz állapotot a listából!</p>

  <div class="mt-6 grid gap-3 sm:grid-cols-5">
    <section
      v-for="(status, key) in statuses"
      :key="key"
      :data-status="key"
      class="min-h-40 rounded-xl p-2"
      :class="over === key ? 'bg-teal-100' : 'bg-slate-200/60'"
      @dragover.prevent="over = key"
      @drop="move(dragged, key)"
    >
      <h2 class="px-1 py-2 text-sm font-semibold">{{ status.label }} ({{ inColumn(key).length }})</h2>

      <article
        v-for="idea in inColumn(key)"
        :key="idea.id"
        draggable="true"
        class="mb-2 cursor-grab rounded-lg bg-white p-3 text-sm shadow-sm"
        @dragstart="dragged = idea.id"
        @dragend="over = null"
      >
        <Link :href="`/ideas/${idea.id}`" class="font-medium hover:underline">{{ idea.title }}</Link>
        <p class="mt-1 text-slate-500">▲ {{ idea.votes }}</p>

        <!-- Billentyűzettel és érintőképernyőn húzni nem lehet, ezért van legördülő lista is -->
        <select :value="idea.status" :aria-label="`${idea.title} állapota`" class="input mt-2 px-1 py-1" @change="move(idea.id, $event.target.value)">
          <option v-for="(item, value) in statuses" :key="value" :value="value">{{ item.label }}</option>
        </select>
      </article>
    </section>
  </div>
</template>
