const fmtMontant = new Intl.NumberFormat('fr-CA', { style: 'currency', currency: 'CAD' });
const fmtDate = new Intl.DateTimeFormat('fr-CA', { day: 'numeric', month: 'long', year: 'numeric' });

/** Fuseau de la boutique : les instants sont stockés en UTC et affichés à l'heure de l'Est. */
export const FUSEAU_BOUTIQUE = 'America/Toronto';
const fmtInstant = new Intl.DateTimeFormat('fr-CA', {
  day: 'numeric', month: 'long', year: 'numeric', timeZone: FUSEAU_BOUTIQUE,
});

export const montant = (n) => fmtMontant.format(n ?? 0);
/** Date calendaire sans heure (ex. date de livraison prévue) : affichée telle quelle. */
export const date = (iso) => (iso ? fmtDate.format(new Date(`${iso.slice(0, 10)}T12:00:00`)) : '—');
/** Instant UTC (ex. date de commande) : converti dans le fuseau de la boutique. Sans décalage indiqué, on suppose UTC. */
export const dateInstant = (iso) => {
  if (!iso) return '—';
  const avecFuseau = /(Z|[+-]\d{2}:?\d{2})$/i.test(iso) ? iso : `${iso}Z`;
  const d = new Date(avecFuseau);
  return Number.isNaN(d.getTime()) ? '—' : fmtInstant.format(d);
};

export const libellesEtat = {
  Confirmee: 'Confirmée',
  EnPreparation: 'En préparation',
  Expediee: 'Expédiée',
  Livree: 'Livrée',
  Annulee: 'Annulée',
};

export const libellesDisponibilite = {
  EnStock: 'En stock',
  StockLimite: 'Stock limité',
  Rupture: 'Rupture de stock',
};
