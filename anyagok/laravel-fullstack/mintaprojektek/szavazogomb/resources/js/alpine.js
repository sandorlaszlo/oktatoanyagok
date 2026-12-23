import Alpine from 'alpinejs';

// Egy gomb állapota (votes) és művelete (vote)
Alpine.data('voteButton', (id, votes) => ({
    votes,

    async vote() {
        const response = await fetch(`/alpine/${id}/vote`, {
            method: 'POST',
            headers: {
                'Accept': 'application/json',
                'X-CSRF-TOKEN': document.querySelector('meta[name=csrf-token]').content,
            },
        });
        const data = await response.json();
        this.votes = data.votes;
    },
}));

Alpine.start();
