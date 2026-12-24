import { createInertiaApp } from '@inertiajs/vue3'
import AppLayout from '@/layouts/AppLayout.vue'

// Az oldalakat az @inertiajs/vite bővítmény keresi meg a resources/js/pages mappában
createInertiaApp({
  title: (title) => (title ? `${title} – Ötletláda` : 'Ötletláda'),
  // 12. rész: minden oldal ebbe az elrendezésbe kerül
  layout: () => AppLayout,
})
