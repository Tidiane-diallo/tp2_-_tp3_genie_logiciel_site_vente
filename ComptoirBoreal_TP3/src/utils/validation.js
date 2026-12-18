// Validations de saisie côté client. Le serveur refait toujours les mêmes vérifications.

const CODE_POSTAL = /^([A-Z]\d[A-Z]) ?(\d[A-Z]\d)$/;

/** Code postal canadien A1A 1A1 (espace facultatif, casse indifférente). */
export const estCodePostalValide = (valeur) => CODE_POSTAL.test((valeur ?? '').trim().toUpperCase());

/** « g6v0a6 » → « G6V 0A6 ». Renvoie la valeur inchangée si elle est invalide. */
export const normaliserCodePostal = (valeur) => {
  const m = (valeur ?? '').trim().toUpperCase().match(CODE_POSTAL);
  return m ? `${m[1]} ${m[2]}` : (valeur ?? '').trim();
};

/** Algorithme de Luhn sur une chaîne de chiffres. */
export const luhn = (chiffres) => {
  let somme = 0;
  let doubler = false;
  for (let i = chiffres.length - 1; i >= 0; i--) {
    let d = chiffres.charCodeAt(i) - 48;
    if (doubler && (d *= 2) > 9) d -= 9;
    somme += d;
    doubler = !doubler;
  }
  return somme % 10 === 0;
};

/** Les espaces servent de séparateurs visuels ; tout autre caractère non numérique est refusé. */
export const chiffresCarte = (numero) => (numero ?? '').replace(/\s+/g, '');

export const validerNumeroCarte = (numero) => {
  const n = chiffresCarte(numero);
  if (!n) return 'Le numéro de carte est obligatoire.';
  if (!/^\d+$/.test(n)) return 'Le numéro de carte ne doit contenir que des chiffres.';
  if (n.length < 13 || n.length > 19) return 'Le numéro de carte doit contenir de 13 à 19 chiffres.';
  if (!luhn(n)) return 'Le numéro de carte est invalide.';
  return null;
};

/** MM/AA ; la carte est valide jusqu'à la fin du mois indiqué. */
export const validerExpiration = (expiration, maintenant = new Date()) => {
  const v = (expiration ?? '').replace(/\s+/g, '');
  if (!v) return 'La date d’expiration est obligatoire.';
  const m = v.match(/^(\d{2})\/(\d{2})$/);
  if (!m) return 'La date d’expiration doit respecter le format MM/AA.';
  const mois = Number(m[1]);
  if (mois < 1 || mois > 12) return 'Le mois d’expiration doit être compris entre 01 et 12.';
  const annee = 2000 + Number(m[2]);
  const courant = maintenant.getFullYear() * 12 + maintenant.getMonth();
  if (annee * 12 + (mois - 1) < courant) return 'La carte est expirée.';
  return null;
};

export const validerCvc = (cvc) => {
  const v = (cvc ?? '').trim();
  if (!v) return 'Le code de sécurité est obligatoire.';
  if (!/^\d{3}$/.test(v)) return 'Le code de sécurité doit contenir 3 chiffres.';
  return null;
};

/** Renvoie { champ: message } pour chaque champ invalide (objet vide si tout est valide). */
export const validerCarte = ({ titulaire, numero, expiration, cvc }, maintenant = new Date()) => {
  const erreurs = {
    titulaire: (titulaire ?? '').trim() ? null : 'Le nom du titulaire est obligatoire.',
    numero: validerNumeroCarte(numero),
    expiration: validerExpiration(expiration, maintenant),
    cvc: validerCvc(cvc),
  };
  return Object.fromEntries(Object.entries(erreurs).filter(([, m]) => m));
};
