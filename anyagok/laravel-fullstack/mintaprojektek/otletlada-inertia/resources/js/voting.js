import { router } from '@inertiajs/vue3'

// Így nézne ki az ötlet, ha a szerver már elfogadta volna a szavazatot
function flipped(idea) {
  return { ...idea, voted: !idea.voted, votes: idea.votes + (idea.voted ? -1 : 1) }
}

export function toggleVote(id) {
  router
    // 1. az oldal adatait azonnal módosítjuk (hiba esetén az Inertia visszaállítja őket)
    .optimistic((props) => {
      if (props.idea) return { idea: flipped(props.idea) } // részletek oldal

      const data = props.ideas.data.map((idea) => (idea.id === id ? flipped(idea) : idea))
      return { ideas: { ...props.ideas, data } } // lista
    })
    // 2. közben elmegy a kérés, és a válasz felülírja a becsült adatokat
    .post(`/ideas/${id}/vote`, {}, { only: ['ideas', 'idea'], preserveScroll: true })
}
