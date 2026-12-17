// CommandesController -> POST /api/commandes/paiement
// Le serveur vérifie le stock (409), soumet la carte au service de paiement (402 PaiementRefuse, panier conservé),
// puis confirme une seule commande : numéro unique, panier vidé, XML de préparation et courriel.
import { post } from './api';

/** PaiementDto : { adresseId, modeLivraison, carte: { numero, titulaire, expiration, cvc } } -> ConfirmationCommandeDto. */
export const payer = (paiementDto) => post('/api/commandes/paiement', paiementDto);
