<script setup>
import { Head, useForm } from '@inertiajs/vue3'
import BaseButton from '@/components/BaseButton.vue'
import BaseCard from '@/components/BaseCard.vue'
import FormField from '@/components/FormField.vue'

const form = useForm({
  name: '',
  email: '',
  password: '',
  password_confirmation: '',
})

function submit() {
  form.post('/register', {
    onFinish: () => form.reset('password', 'password_confirmation'),
  })
}
</script>

<template>
  <Head title="Regisztráció" />

  <h1 class="mb-6 text-2xl font-bold">Regisztráció</h1>
  <BaseCard>
    <form class="space-y-4" @submit.prevent="submit">
      <FormField name="name" label="Név" :error="form.errors.name">
        <input id="name" v-model="form.name" type="text" autocomplete="name" class="input" />
      </FormField>

      <FormField name="email" label="E-mail-cím" :error="form.errors.email">
        <input id="email" v-model="form.email" type="email" autocomplete="username" class="input" />
      </FormField>

      <FormField name="password" label="Jelszó (legalább 8 karakter)" :error="form.errors.password">
        <input id="password" v-model="form.password" type="password" autocomplete="new-password" class="input" />
      </FormField>

      <FormField name="password_confirmation" label="Jelszó még egyszer">
        <input id="password_confirmation" v-model="form.password_confirmation" type="password" autocomplete="new-password" class="input" />
      </FormField>

      <BaseButton :disabled="form.processing">Regisztrálok</BaseButton>
    </form>
  </BaseCard>
</template>
