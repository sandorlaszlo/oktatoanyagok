<script setup>
import { ref, watch } from 'vue'
import { useHttp } from '@inertiajs/vue3'

const props = defineProps({
  title: { type: String, required: true },
})

const similar = ref([])
// Ugyanolyan, mint a useForm, de nem vált oldalt: a választ mi kapjuk meg
const http = useHttp({ title: '' })

let timer
watch(() => props.title, (title) => {
  clearTimeout(timer)
  timer = setTimeout(async () => {
    http.title = title
    similar.value = await http.get('/ideas/similar')
  }, 400)
})
</script>

<template>
  <div v-if="similar.length > 0" class="rounded-lg bg-amber-50 px-4 py-3 text-sm">
    <p class="font-medium">Hasonló ötlet már van:</p>
    <ul class="mt-1 list-disc pl-5">
      <li v-for="idea in similar" :key="idea.id">
        <a :href="`/ideas/${idea.id}`" target="_blank" class="text-teal-700 hover:underline">{{ idea.title }}</a>
      </li>
    </ul>
  </div>
</template>
