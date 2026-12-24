import { mount } from '@vue/test-utils'
import { beforeEach, expect, test, vi } from 'vitest'
import VoteButton from '@/components/VoteButton.vue'
import { toggleVote } from '@/voting.js'

// A szavazás kérést küldene, ezért a tesztben egy ál-függvény áll a helyén
vi.mock('@/voting.js', () => ({ toggleVote: vi.fn() }))

const idea = { id: 9, votes: 12, voted: false, can: { vote: true } }

beforeEach(() => vi.clearAllMocks())

test('a szavazatok számát mutatja', () => {
  const button = mount(VoteButton, { props: { idea } })

  expect(button.text()).toBe('▲ 12')
  expect(button.attributes('aria-pressed')).toBe('false')
})

test('kattintásra az ötlet azonosítójával szavaz', async () => {
  const button = mount(VoteButton, { props: { idea } })
  await button.trigger('click')

  expect(toggleVote).toHaveBeenCalledWith(9)
})

test('ha nem lehet szavazni, a gomb nem kattintható', async () => {
  const button = mount(VoteButton, { props: { idea: { ...idea, can: { vote: false } } } })
  await button.trigger('click')

  expect(button.attributes('disabled')).toBeDefined()
  expect(toggleVote).not.toHaveBeenCalled()
})
