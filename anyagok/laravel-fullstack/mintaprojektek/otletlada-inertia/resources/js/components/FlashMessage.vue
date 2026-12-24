<script setup>
import { computed } from 'vue'
import { usePage } from '@inertiajs/vue3'

// Az Inertia::flash('success', …) és az Inertia::flash('error', …) üzenete: egyszer jelenik meg.
// 15. rész: a szavazás hibája a validációs hibák között érkezik.
const page = usePage()
const error = computed(() => page.flash.error ?? page.props.errors.vote)
</script>

<template>
  <p v-if="page.flash.success" role="status" class="mb-6 rounded-lg bg-emerald-100 px-4 py-3 text-emerald-900">
    {{ page.flash.success }}
  </p>
  <p v-if="error" role="alert" class="mb-6 rounded-lg bg-rose-100 px-4 py-3 text-rose-900">
    {{ error }}
  </p>
</template>
