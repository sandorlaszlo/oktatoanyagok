<script setup>
import { router, Head } from '@inertiajs/vue3'

// Ezt az Inertia::render() második paramétere adja át
defineProps({ ideas: Array })

function vote(idea) {
  router.post(`/inertia/${idea.id}/vote`, {}, { preserveScroll: true })
}
</script>

<template>
  <Head title="Inertia + Vue" />
  <nav>
    <a href="/blade">Blade</a>
    <a href="/alpine">Alpine.js</a>
    <a href="/livewire">Livewire</a>
    <a href="/inertia">Inertia + Vue</a>
    <a href="http://localhost:5174">REST API + külön frontend</a>
  </nav>
  <h1>Inertia + Vue</h1>
  <div v-for="idea in ideas" :key="idea.id" class="idea">
    <span>{{ idea.title }}</span>
    <button @click="vote(idea)">▲ {{ idea.votes }}</button>
  </div>
</template>
