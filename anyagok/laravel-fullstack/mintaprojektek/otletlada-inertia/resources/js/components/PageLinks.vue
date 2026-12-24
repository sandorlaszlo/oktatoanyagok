<script setup>
import { Link } from '@inertiajs/vue3'

// A Laravel lapozója: links (prev, next) és meta (current_page, last_page, links…)
defineProps({
  links: { type: Object, required: true },
  meta: { type: Object, required: true },
})
</script>

<template>
  <nav v-if="meta.last_page > 1" class="mt-6 flex items-center justify-center gap-6" aria-label="Lapozás">
    <Link v-if="links.prev" :href="links.prev" :only="['ideas', 'filters']" class="text-teal-700 hover:underline">← Előző</Link>
    <span>{{ meta.current_page }} / {{ meta.last_page }}. oldal</span>
    <Link v-if="links.next" :href="links.next" :only="['ideas', 'filters']" class="text-teal-700 hover:underline">Következő →</Link>
  </nav>
</template>
