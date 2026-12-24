<script setup>
import { Head, Link, useForm } from '@inertiajs/vue3'
import BaseButton from '@/components/BaseButton.vue'
import BaseCard from '@/components/BaseCard.vue'
import FormField from '@/components/FormField.vue'

const form = useForm({
  email: '',
  password: '',
  remember: false,
})

function submit() {
  form.post('/login', {
    onFinish: () => form.reset('password'), // a jelszó ne maradjon a mezőben
  })
}
</script>

<template>
  <Head title="Belépés" />

  <h1 class="mb-6 text-2xl font-bold">Belépés</h1>
  <BaseCard>
    <form class="space-y-4" @submit.prevent="submit">
      <FormField name="email" label="E-mail-cím" :error="form.errors.email">
        <input id="email" v-model="form.email" type="email" autocomplete="username" class="input" />
      </FormField>

      <FormField name="password" label="Jelszó" :error="form.errors.password">
        <input id="password" v-model="form.password" type="password" autocomplete="current-password" class="input" />
      </FormField>

      <label class="flex items-center gap-2">
        <input v-model="form.remember" type="checkbox" /> Maradjak belépve
      </label>

      <BaseButton :disabled="form.processing">Belépek</BaseButton>
    </form>
  </BaseCard>

  <p class="mt-4">Nincs még fiókod? <Link href="/register" class="text-teal-700 hover:underline">Regisztrálj!</Link></p>
</template>
