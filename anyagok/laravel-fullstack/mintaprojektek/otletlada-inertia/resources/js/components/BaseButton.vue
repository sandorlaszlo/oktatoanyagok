<script setup>
defineProps({
  variant: { type: String, default: 'primary' },
})

const styles = {
  primary: 'bg-teal-700 text-white hover:bg-teal-800',
  secondary: 'bg-slate-200 text-slate-800 hover:bg-slate-300',
  danger: 'bg-rose-700 text-white hover:bg-rose-800',
}
</script>

<template>
  <button class="cursor-pointer rounded-lg px-4 py-2 font-medium disabled:cursor-default disabled:opacity-60" :class="styles[variant]">
    <slot />
  </button>
</template>
