<script setup>
import { onMounted, ref } from 'vue'

const API = 'http://localhost:8000/api'
const ideas = ref([])

// A lista betöltése, amikor megjelent az oldal
onMounted(async () => {
  const response = await fetch(`${API}/ideas`)
  ideas.value = await response.json()
})

async function vote(idea) {
  const response = await fetch(`${API}/ideas/${idea.id}/vote`, {
    method: 'POST',
    headers: { Accept: 'application/json' },
  })
  const data = await response.json()
  idea.votes = data.votes
}
</script>

<template>
  <h1>REST API + külön frontend</h1>
  <div v-for="idea in ideas" :key="idea.id" class="idea">
    <span>{{ idea.title }}</span>
    <button @click="vote(idea)">▲ {{ idea.votes }}</button>
  </div>
</template>
