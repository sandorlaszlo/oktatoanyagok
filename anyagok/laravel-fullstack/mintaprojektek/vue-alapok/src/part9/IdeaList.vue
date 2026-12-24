<script setup>
import { computed, onMounted, ref, watch } from 'vue'

// 9. rész: minden egyetlen komponensben. A 10. részben ezt bontjuk fel.

const ideas = ref([])
const loading = ref(true)
const error = ref('')

onMounted(async () => {
  try {
    const response = await fetch('/ideas.json')
    if (!response.ok) throw new Error('HTTP ' + response.status)
    ideas.value = await response.json()
  } catch {
    error.value = 'Az ötleteket nem sikerült betölteni.'
  } finally {
    loading.value = false
  }
})

// Szűrők
const q = ref('')
const category = ref('')
const sort = ref(localStorage.getItem('sort') ?? 'popular')

watch(sort, (value) => localStorage.setItem('sort', value))

const categories = computed(() => [...new Set(ideas.value.map((idea) => idea.category))].sort((a, b) => a.localeCompare(b, 'hu')))

const visible = computed(() => {
  const term = q.value.trim().toLowerCase()

  return ideas.value
    .filter((idea) => (idea.title + ' ' + idea.body).toLowerCase().includes(term))
    .filter((idea) => category.value === '' || idea.category === category.value)
    .toSorted((a, b) => (sort.value === 'title' ? a.title.localeCompare(b.title, 'hu') : b.votes - a.votes))
})

// Új ötlet
const title = ref('')
const newCategory = ref('Egyéb')
const formError = ref('')

function add() {
  if (title.value.trim().length < 5) {
    formError.value = 'A cím legalább 5 karakter legyen.'
    return
  }

  ideas.value.push({
    id: Date.now(),
    title: title.value.trim(),
    body: '',
    category: newCategory.value,
    votes: 0,
  })
  title.value = ''
  formError.value = ''
}

function remove(id) {
  ideas.value = ideas.value.filter((idea) => idea.id !== id)
}
</script>

<template>
  <h1 class="text-2xl font-bold">Ötletek</h1>

  <p v-if="loading" class="mt-4 text-slate-500">Betöltés…</p>
  <p v-else-if="error" class="mt-4 text-rose-700">{{ error }}</p>

  <template v-else>
    <p class="text-slate-500">{{ visible.length }} / {{ ideas.length }} ötlet látszik</p>

    <div class="my-4 flex flex-wrap gap-3">
      <input v-model="q" type="search" placeholder="Keresés…" aria-label="Keresés" class="grow rounded-lg border border-slate-300 bg-white px-3 py-2" />

      <select v-model="category" aria-label="Kategória" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
        <option value="">minden kategória</option>
        <option v-for="name in categories" :key="name">{{ name }}</option>
      </select>

      <select v-model="sort" aria-label="Rendezés" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
        <option value="popular">népszerűség</option>
        <option value="title">cím szerint</option>
      </select>
    </div>

    <ul class="space-y-2">
      <li v-for="idea in visible" :key="idea.id" class="flex items-center gap-4 rounded-lg bg-white px-4 py-3 shadow-sm">
        <button type="button" class="w-16 cursor-pointer rounded-lg bg-teal-700 py-1 font-medium text-white" @click="idea.votes++">
          ▲ {{ idea.votes }}
        </button>
        <span class="grow">
          <strong>{{ idea.title }}</strong>
          <span class="block text-sm text-slate-500">{{ idea.category }}</span>
        </span>
        <button type="button" class="cursor-pointer text-rose-700 hover:underline" @click="remove(idea.id)">Törlés</button>
      </li>
    </ul>
    <p v-if="visible.length === 0" class="text-slate-500">Nincs a feltételeknek megfelelő ötlet.</p>

    <form class="mt-6 flex flex-wrap items-start gap-3" @submit.prevent="add">
      <div class="grow">
        <input v-model="title" type="text" placeholder="Új ötlet címe" aria-label="Új ötlet címe" class="w-full rounded-lg border border-slate-300 bg-white px-3 py-2" />
        <p v-if="formError" class="mt-1 text-sm text-rose-700">{{ formError }}</p>
      </div>
      <select v-model="newCategory" aria-label="Az új ötlet kategóriája" class="rounded-lg border border-slate-300 bg-white px-3 py-2">
        <option v-for="name in [...categories, 'Egyéb']" :key="name">{{ name }}</option>
      </select>
      <button class="cursor-pointer rounded-lg bg-teal-700 px-4 py-2 font-medium text-white">Hozzáadom</button>
    </form>
  </template>
</template>
