import { BoardGame } from '../models/board-game.model';

// Mintaadatok. Egy valódi alkalmazásban ezek egy szerverről (API-ból) jönnének.
export const GAMES: BoardGame[] = [
  { id: 1, name: 'Catan', category: 'Stratégiai', minPlayers: 3, maxPlayers: 4, playTime: 75, rating: 4, tags: ['kocka', 'kereskedés'], lent: false },
  { id: 2, name: 'Carcassonne', category: 'Családi', minPlayers: 2, maxPlayers: 5, playTime: 40, rating: 5, tags: ['lapka', 'térképépítés'], lent: false },
  { id: 3, name: 'Dixit', category: 'Party', minPlayers: 3, maxPlayers: 6, playTime: 30, rating: 5, tags: ['kártya', 'fantázia'], lent: true },
  { id: 4, name: 'Pandemic', category: 'Kooperatív', minPlayers: 2, maxPlayers: 4, playTime: 45, rating: 4, tags: ['kártya', 'csapatmunka'], lent: false },
  { id: 5, name: 'Azul', category: 'Családi', minPlayers: 2, maxPlayers: 4, playTime: 40, rating: 4, tags: ['lapka'], lent: false },
  { id: 6, name: 'Codenames', category: 'Party', minPlayers: 4, maxPlayers: 8, playTime: 15, rating: 3, tags: ['szavak', 'csapatmunka'], lent: false },
  { id: 7, name: 'Splendor', category: 'Stratégiai', minPlayers: 2, maxPlayers: 4, playTime: 30, rating: 4, tags: ['kártya', 'gyűjtögetés'], lent: true },
  { id: 8, name: 'Dobble', category: 'Kártyajáték', minPlayers: 2, maxPlayers: 8, playTime: 10, rating: 3, tags: ['kártya', 'gyorsaság'], lent: false },
  { id: 9, name: 'Ticket to Ride', category: 'Családi', minPlayers: 2, maxPlayers: 5, playTime: 60, rating: 5, tags: ['térképépítés', 'gyűjtögetés'], lent: false },
  { id: 10, name: '7 Wonders', category: 'Stratégiai', minPlayers: 3, maxPlayers: 7, playTime: 30, rating: 4, tags: ['kártya'], lent: false },
  { id: 11, name: 'Hanabi', category: 'Kooperatív', minPlayers: 2, maxPlayers: 5, playTime: 25, rating: 3, tags: ['kártya', 'csapatmunka'], lent: false },
  { id: 12, name: 'Activity', category: 'Party', minPlayers: 3, maxPlayers: 16, playTime: 60, rating: 3, tags: ['szavak', 'mutogatás'], lent: false },
];

// A címkék, amelyek közül az űrlapon választani lehet
export const TAGS: string[] = [
  'csapatmunka', 'fantázia', 'gyorsaság', 'gyűjtögetés', 'kártya', 'kereskedés',
  'kocka', 'lapka', 'mutogatás', 'szavak', 'térképépítés',
];
