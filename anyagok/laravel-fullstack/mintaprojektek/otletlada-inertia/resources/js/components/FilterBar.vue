<script setup>
import { statuses } from '@/statuses.js'

defineProps({
  categories: { type: Array, required: true },
})

const q = defineModel('q')
const category = defineModel('category')
const status = defineModel('status')
const sort = defineModel('sort')
</script>

<template>
  <div class="flex flex-wrap gap-3">
    <input v-model="q" type="search" placeholder="Keresés…" aria-label="Keresés" class="input w-auto grow" />

    <select v-model="category" aria-label="Kategória" class="input w-auto">
      <option value="">minden kategória</option>
      <option v-for="item in categories" :key="item.id" :value="item.id">{{ item.name }}</option>
    </select>

    <select v-model="status" aria-label="Állapot" class="input w-auto">
      <option value="">minden állapot</option>
      <option v-for="(item, value) in statuses" :key="value" :value="value">{{ item.label }}</option>
    </select>

    <select v-model="sort" aria-label="Sorrend" class="input w-auto">
      <option value="">legtöbb szavazat</option>
      <option value="newest">legújabb</option>
      <option value="title">cím</option>
    </select>
  </div>
</template>
