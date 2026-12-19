export type EventScene = 'koncert' | 'sport' | 'pozoriste' | 'festival' | 'komedija' | 'kino';

const SCENES: EventScene[] = ['koncert', 'sport', 'pozoriste', 'festival', 'komedija', 'kino'];

/** category name (lower case, no accents) -> illustration; the first match wins */
const KEYWORDS: [RegExp, EventScene][] = [
  [/konc|muzik|music|rock|pop/, 'koncert'],
  [/sport|fudbal|nogomet|utakm|kosark|derbi/, 'sport'],
  [/pozori|predstav|teatar|theat/, 'pozoriste'],
  [/festival/, 'festival'],
  [/komed|stand/, 'komedija'],
  [/kino|film|cinema/, 'kino']
];

/** Picks the illustration for a category name (used by the event card and the event details page). */
export function sceneFor(categoryName: string | null | undefined): EventScene {
  const name = (categoryName ?? '')
    .toLowerCase()
    .normalize('NFD')
    .replace(/[\u0300-\u036f]/g, '');
  const match = KEYWORDS.find(([pattern]) => pattern.test(name));
  if (match) {
    return match[1];
  }
  // unknown category: a stable pick, so the same category always gets the same picture
  let hash = 0;
  for (const ch of name) {
    hash = (hash * 31 + ch.charCodeAt(0)) % 997;
  }
  return SCENES[hash % SCENES.length];
}

/** relative to <base href>, so it works on every route */
export function illustrationFor(categoryName: string | null | undefined): string {
  return `illustrations/${sceneFor(categoryName)}.svg`;
}