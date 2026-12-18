import { describe, expect, it } from 'vitest';
import { date, dateInstant } from './format';

describe('affichage des dates (bogue 4)', () => {
  it('une commande du 17 décembre à 22 h 15 (heure de l’Est) reste le 17 décembre', () => {
    // 22 h 15 HNE = 3 h 15 UTC le lendemain
    expect(dateInstant('2026-12-18T03:15:00Z')).toBe('17 décembre 2026');
  });

  it('une date sans fuseau est interprétée comme UTC', () => {
    expect(dateInstant('2026-12-18T03:15:00')).toBe('17 décembre 2026');
  });

  it('accepte un décalage explicite', () => {
    expect(dateInstant('2026-12-17T22:15:00-05:00')).toBe('17 décembre 2026');
  });

  it('heure avancée de l’Est (été)', () => {
    expect(dateInstant('2026-07-01T03:30:00Z')).toBe('30 juin 2026');
  });

  it('valeur absente ou invalide', () => {
    expect(dateInstant(null)).toBe('—');
    expect(dateInstant('pas une date')).toBe('—');
  });

  it('une date calendaire (livraison prévue) n’est pas décalée', () => {
    expect(date('2026-12-21T00:00:00')).toBe('21 décembre 2026');
  });
});
