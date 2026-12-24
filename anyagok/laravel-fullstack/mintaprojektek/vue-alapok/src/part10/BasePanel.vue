<script setup>
import { ref } from 'vue'

defineProps({
  title: { type: String, required: true },
})

const open = ref(false)

function close() {
  open.value = false
}
</script>

<template>
  <section class="rounded-xl border border-slate-300 bg-white">
    <button type="button" class="flex w-full cursor-pointer justify-between px-5 py-3 font-semibold" :aria-expanded="open" @click="open = !open">
      <slot name="title">{{ title }}</slot>
      <span>{{ open ? '−' : '+' }}</span>
    </button>
    <div v-if="open" class="border-t border-slate-200 p-5">
      <slot :close="close" />
    </div>
  </section>
</template>
