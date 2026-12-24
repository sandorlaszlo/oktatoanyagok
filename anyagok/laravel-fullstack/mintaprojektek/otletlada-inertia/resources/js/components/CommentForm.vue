<script setup>
import { Form } from '@inertiajs/vue3'
import BaseButton from '@/components/BaseButton.vue'
import FormField from '@/components/FormField.vue'

defineProps({
  ideaId: { type: Number, required: true },
})
</script>

<template>
  <!-- A <Form> a mezők name tulajdonságából szedi össze az adatokat, nem kell hozzá v-model -->
  <Form
    v-slot="{ errors, processing }"
    :action="`/ideas/${ideaId}/comments`"
    method="post"
    reset-on-success
    :options="{ preserveScroll: true }"
    class="mt-6 space-y-3"
  >
    <FormField name="comment" label="Hozzászólás" :error="errors.comment">
      <textarea id="comment" name="comment" rows="3" class="input"></textarea>
    </FormField>
    <BaseButton :disabled="processing">Elküldöm</BaseButton>
  </Form>
</template>
