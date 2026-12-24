<script setup>
import { computed } from 'vue'
import { Link, usePage } from '@inertiajs/vue3'

const props = defineProps({
  href: { type: String, required: true },
})

// A page.url az aktuális cím, például /ideas?q=wifi
const page = usePage()
const active = computed(() => page.url.split('?')[0] === props.href)
</script>

<template>
  <Link :href="href" :class="active ? 'font-semibold text-teal-700' : 'text-slate-600 hover:text-teal-700'" :aria-current="active ? 'page' : undefined">
    <slot />
  </Link>
</template>
