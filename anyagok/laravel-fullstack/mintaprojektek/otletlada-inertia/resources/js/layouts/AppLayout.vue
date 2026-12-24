<script setup>
import { computed } from 'vue'
import { Link, usePage } from '@inertiajs/vue3'
import FlashMessage from '@/components/FlashMessage.vue'
import NavLink from '@/components/NavLink.vue'

// A közös adatok a HandleInertiaRequests::share() metódusból jönnek
const page = usePage()
const user = computed(() => page.props.auth.user)
</script>

<template>
  <header class="bg-white shadow-sm">
    <nav class="mx-auto flex max-w-4xl flex-wrap items-center gap-x-6 gap-y-2 px-4 py-3">
      <Link href="/ideas" class="text-lg font-bold text-teal-700">Ötletláda</Link>
      <NavLink href="/ideas">Ötletek</NavLink>
      <NavLink v-if="user" href="/ideas/create">Új ötlet</NavLink>
      <NavLink v-if="user?.is_admin" href="/board">Tábla</NavLink>
      <NavLink href="/about">Mi ez?</NavLink>

      <div class="ml-auto flex items-center gap-4">
        <template v-if="user">
          <span class="text-slate-500">{{ user.name }}</span>
          <Link href="/logout" method="post" as="button" class="cursor-pointer text-teal-700 hover:underline">Kilépés</Link>
        </template>
        <template v-else>
          <NavLink href="/login">Belépés</NavLink>
          <NavLink href="/register">Regisztráció</NavLink>
        </template>
      </div>
    </nav>
  </header>

  <main class="mx-auto max-w-4xl px-4 py-8">
    <FlashMessage />
    <slot />
  </main>
</template>
