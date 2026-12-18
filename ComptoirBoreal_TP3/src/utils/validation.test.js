import { describe, expect, it } from 'vitest';
import {
  estCodePostalValide, normaliserCodePostal, luhn, validerCarte, validerCvc, validerExpiration, validerNumeroCarte,
} from './validation';

describe('code postal canadien (bogue 3a)', () => {
  it.each(['G6V 0A6', 'g6v0a6', 'H2X 1Y4', ' h2x1y4 '])('accepte « %s »', (v) => {
    expect(estCodePostalValide(v)).toBe(true);
  });

  it.each(['12345', '', 'G6V 0A', 'G6V  0A6', '6GV 0A6', 'G6V-0A6', 'GGV 0A6'])('refuse « %s »', (v) => {
    expect(estCodePostalValide(v)).toBe(false);
  });

  it('normalise en majuscules avec espace', () => {
    expect(normaliserCodePostal('g6v0a6')).toBe('G6V 0A6');
    expect(normaliserCodePostal(' h2x 1y4 ')).toBe('H2X 1Y4');
  });

  it('laisse une valeur invalide inchangée (le serveur la refusera)', () => {
    expect(normaliserCodePostal('12345')).toBe('12345');
  });
});

describe('carte de paiement (correction 7)', () => {
  const maintenant = new Date(2026, 11, 17); // 17 décembre 2026

  it('contrôle de Luhn', () => {
    expect(luhn('4111111111111111')).toBe(true);
    expect(luhn('4111111111111112')).toBe(false);
  });

  it('numéro : chiffres seulement, 13 à 19 chiffres, Luhn', () => {
    expect(validerNumeroCarte('4111 1111 1111 1111')).toBeNull();
    expect(validerNumeroCarte('')).toMatch(/obligatoire/);
    expect(validerNumeroCarte('4111-1111-1111-1111')).toMatch(/chiffres/);
    expect(validerNumeroCarte('41111111111')).toMatch(/13 à 19/);
    expect(validerNumeroCarte('41111111111111111111')).toMatch(/13 à 19/);
    expect(validerNumeroCarte('4111111111111112')).toMatch(/invalide/);
  });

  it('expiration MM/AA valide et non expirée', () => {
    expect(validerExpiration('12/26', maintenant)).toBeNull(); // valide jusqu'à la fin du mois courant
    expect(validerExpiration('01/30', maintenant)).toBeNull();
    expect(validerExpiration('11/26', maintenant)).toMatch(/expirée/);
    expect(validerExpiration('13/27', maintenant)).toMatch(/01 et 12/);
    expect(validerExpiration('00/27', maintenant)).toMatch(/01 et 12/);
    expect(validerExpiration('1227', maintenant)).toMatch(/MM\/AA/);
    expect(validerExpiration('', maintenant)).toMatch(/obligatoire/);
  });

  it('code de sécurité : exactement 3 chiffres', () => {
    expect(validerCvc('123')).toBeNull();
    expect(validerCvc('12')).toMatch(/3 chiffres/);
    expect(validerCvc('1234')).toMatch(/3 chiffres/);
    expect(validerCvc('12a')).toMatch(/3 chiffres/);
  });

  it('renvoie une erreur par champ invalide', () => {
    expect(validerCarte({ titulaire: 'A. Bah', numero: '4111111111111111', expiration: '12/27', cvc: '123' }, maintenant))
      .toEqual({});
    const erreurs = validerCarte({ titulaire: '', numero: '1234', expiration: '10/20', cvc: '1' }, maintenant);
    expect(Object.keys(erreurs).sort()).toEqual(['cvc', 'expiration', 'numero', 'titulaire']);
  });
});
