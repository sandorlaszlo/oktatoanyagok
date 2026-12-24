<script setup>
import { ref } from 'vue'

const props = defineProps({
  categories: { type: Array, required: true },
})

const emit = defineEmits(['save'])

const empty = () => ({ title: '', body: '', category: props.categories[0] ?? '' })
const form = ref(empty())
const errors = ref({})

function submit() {
  errors.value = {}
  if (form.value.title.trim().length < 5) errors.value.title = 'A cím legalább 5 karakter legyen.'
  if (form.value.body.trim().length < 10) errors.value.body = 'A leírás legalább 10 karakter legyen.'
  if (Object.keys(errors.value).length > 0) return

  emit('save', { ...form.value })
  form.value = empty()
}
</script>

<template>
  <form class="space-y-3" @submit.prevent="submit">
    <div class="flex flex-wrap gap-3">
      <div class="grow">
        <input v-model="form.title" type="text" placeholder="Cím" aria-label="Cím" class="w-full rounded-lg border border-slate-300 px-3 py-2" />
        <p v-if="errors.title" class="mt-1 text-sm text-rose-700">{{ errors.title }}</p>
      </div>
      <select v-model="form.category" aria-label="Kategória" class="self-start rounded-lg border border-slate-300 px-3 py-2">
        <option v-for="name in categories" :key="name">{{ name }}</option>
      </select>
    </div>

    <textarea v-model="form.body" rows="3" placeholder="Leírás" aria-label="Leírás" class="w-full rounded-lg border border-slate-300 px-3 py-2"></textarea>
    <p v-if="errors.body" class="text-sm text-rose-700">{{ errors.body }}</p>

    <button class="cursor-pointer rounded-lg bg-teal-700 px-4 py-2 font-medium text-white">Beküldöm</button>
  </form>
</template>
