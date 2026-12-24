<script setup>
import { useForm } from '@inertiajs/vue3'
import BaseButton from '@/components/BaseButton.vue'
import FormField from '@/components/FormField.vue'
import SimilarIdeas from '@/components/SimilarIdeas.vue'

const props = defineProps({
  categories: { type: Array, required: true },
  idea: { type: Object, default: null }, // módosításnál a meglévő ötlet
})

const form = useForm({
  title: props.idea?.title ?? '',
  category_id: props.idea?.category_id ?? '',
  body: props.idea?.body ?? '',
})

function submit() {
  if (props.idea) {
    form.put(`/ideas/${props.idea.id}`)
  } else {
    form.post('/ideas')
  }
}
</script>

<template>
  <form class="space-y-4" @submit.prevent="submit">
    <FormField name="title" label="Cím" :error="form.errors.title">
      <input id="title" v-model="form.title" type="text" class="input" />
    </FormField>

    <SimilarIdeas v-if="!idea" :title="form.title" />

    <FormField name="category_id" label="Kategória" :error="form.errors.category_id">
      <select id="category_id" v-model="form.category_id" class="input">
        <option value="">Válassz!</option>
        <option v-for="category in categories" :key="category.id" :value="category.id">{{ category.name }}</option>
      </select>
    </FormField>

    <FormField name="body" label="Leírás" :error="form.errors.body">
      <textarea id="body" v-model="form.body" rows="5" class="input"></textarea>
    </FormField>

    <BaseButton :disabled="form.processing">{{ idea ? 'Mentés' : 'Beküldöm' }}</BaseButton>
  </form>
</template>
