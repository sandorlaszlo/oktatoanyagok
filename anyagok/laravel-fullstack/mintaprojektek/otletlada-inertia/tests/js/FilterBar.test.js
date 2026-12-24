import { mount } from '@vue/test-utils'
import { expect, test } from 'vitest'
import FilterBar from '@/components/FilterBar.vue'

const categories = [{ id: 1, name: 'Épület' }, { id: 2, name: 'Étkezés' }]

function mountBar(props = {}) {
  return mount(FilterBar, { props: { categories, q: '', category: '', status: '', sort: '', ...props } })
}

test('a keresőmező jelzi a szülőnek, mit írtak be', async () => {
  const bar = mountBar()
  await bar.get('input').setValue('wifi')

  expect(bar.emitted('update:q')).toEqual([['wifi']])
})

test('a kiválasztott kategória azonosítóját adja vissza', async () => {
  const bar = mountBar()
  await bar.get('select[aria-label="Kategória"]').findAll('option')[2].setValue() // Étkezés

  expect(bar.emitted('update:category')).toEqual([[2]])
})

test('a kapott értékek látszanak a mezőkben', () => {
  const bar = mountBar({ q: 'terem', status: 'planned' })

  expect(bar.get('input').element.value).toBe('terem')
  expect(bar.get('select[aria-label="Állapot"]').element.value).toBe('planned')
})
