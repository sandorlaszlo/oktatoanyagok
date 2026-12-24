<script setup>
import { Head, Link } from '@inertiajs/vue3'
import BaseCard from '@/components/BaseCard.vue'

const props = defineProps({
  status: { type: Number, required: true },
})

const messages = {
  403: 'Ehhez nincs jogod.',
  404: 'Ezt az oldalt nem találjuk.',
}
const message = messages[props.status] ?? 'Hiba történt a szerveren.'
</script>

<template>
  <Head :title="message" />

  <h1 class="mb-6 text-2xl font-bold">{{ status }}</h1>
  <BaseCard>
    <p>{{ message }}</p>
    <p class="mt-4"><Link href="/ideas" class="text-teal-700 hover:underline">Vissza a listához</Link></p>
  </BaseCard>
</template>
