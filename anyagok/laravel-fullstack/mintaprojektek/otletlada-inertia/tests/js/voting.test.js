import { router } from '@inertiajs/vue3'
import { expect, test, vi } from 'vitest'
import { toggleVote } from '@/voting.js'

vi.mock('@inertiajs/vue3', () => {
  const router = { optimistic: vi.fn(() => router), post: vi.fn() }
  return { router }
})

test('az azonnali módosítás csak a megadott ötletet érinti', () => {
  toggleVote(2)
  const change = router.optimistic.mock.calls[0][0] // a függvény, amelyet az optimistic() kapott
  const props = { ideas: { data: [{ id: 1, votes: 5, voted: false }, { id: 2, votes: 3, voted: true }], meta: { total: 2 } } }

  expect(change(props)).toEqual({
    ideas: { data: [{ id: 1, votes: 5, voted: false }, { id: 2, votes: 2, voted: false }], meta: { total: 2 } },
  })
  expect(router.post).toHaveBeenCalledWith('/ideas/2/vote', {}, { only: ['ideas', 'idea'], preserveScroll: true })
})
