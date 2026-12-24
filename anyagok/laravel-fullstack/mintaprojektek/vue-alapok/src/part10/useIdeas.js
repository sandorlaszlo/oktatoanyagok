import { computed, onMounted, ref } from 'vue'

// Composable: a lista állapota és műveletei, megjelenés nélkül.
export function useIdeas() {
  const ideas = ref([])
  const loading = ref(true)
  const error = ref('')

  const q = ref('')
  const category = ref('')

  onMounted(async () => {
    try {
      const response = await fetch('/ideas.json')
      if (!response.ok) throw new Error('HTTP ' + response.status)
      const data = await response.json()
      // A "már szavaztam rá" jelet a szerver adná, itt mi tesszük hozzá
      ideas.value = data.map((idea) => ({ ...idea, voted: false }))
    } catch {
      error.value = 'Az ötleteket nem sikerült betölteni.'
    } finally {
      loading.value = false
    }
  })

  const categories = computed(() => [...new Set(ideas.value.map((idea) => idea.category))].sort((a, b) => a.localeCompare(b, 'hu')))

  const visible = computed(() => {
    const term = q.value.trim().toLowerCase()

    return ideas.value
      .filter((idea) => (idea.title + ' ' + idea.body).toLowerCase().includes(term))
      .filter((idea) => category.value === '' || idea.category === category.value)
      .toSorted((a, b) => b.votes - a.votes)
  })

  function toggleVote(id) {
    const idea = ideas.value.find((idea) => idea.id === id)
    idea.votes += idea.voted ? -1 : 1
    idea.voted = !idea.voted
  }

  function add(data) {
    ideas.value.push({ id: Date.now(), status: 'new', user: 'Kovács Anna', votes: 0, voted: false, comments: 0, ...data })
  }

  return { ideas, loading, error, q, category, categories, visible, toggleVote, add }
}
